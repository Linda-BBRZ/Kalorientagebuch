using Kalorientagebuch.Data;
using Kalorientagebuch.Interfaces;
using Kalorientagebuch.Models.Requests;
using Kalorientagebuch.Models.Responses;
using Kalorientagebuch.Viewmodels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Kalorientagebuch.Controllers
{
    public class EntryController : Controller
    {
        private readonly KalorientagebuchDbContext _context;

        private readonly IEntryMapper _entryMapper;
        private readonly IEntryService _entryService;

        public EntryController(KalorientagebuchDbContext context, IEntryMapper entryMapper, IEntryService entryService)
        {
            _context = context;
            _entryMapper = entryMapper;
            _entryService = entryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IndexEntryViewModel indexEntryViewModel = new IndexEntryViewModel();
            indexEntryViewModel.Entries = await _context.Entries.Include(c => c.Category)
                .Select(e => _entryMapper.Map(e)).ToListAsync();
            return View(indexEntryViewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            EntryCreateResponse entryCreateResponse = new EntryCreateResponse();
            entryCreateResponse.Categories = new SelectList(_context.Categories.ToList(), "Id", "Caption");
            return View(entryCreateResponse);
        }

        [HttpPost]
        //[Authorize]
        public async Task<IActionResult> Save(EntryCreateResponse entryCreateResponse)
        {
            //SetViewData();
            //if (!User.Identity.IsAuthenticated)
            //{
            //    ModelState.AddModelError(string.Empty, "Sie müssen angemeldet sein, um einen Eintrag zu erstellen.");
            //}
            entryCreateResponse.Categories = new SelectList(_context.Categories.ToList(), "Id", "Caption");

            //if (!entryCreateRequest.CategoryId.HasValue)
            //{
            //    ModelState.AddModelError(nameof(entryCreateRequest.CategoryId), "CategoryId darf nicht leer sein");
            //    return View("~/Views/Entry/Create.cshtml", entryCreateRequest);
            //}
            if (!entryCreateResponse.CaloriesAmount.HasValue)
            {
                ModelState.AddModelError(nameof(entryCreateResponse.CaloriesAmount), "Kalorienmenge darf nicht leer sein");
                return View("~/Views/Entry/Create.cshtml", entryCreateResponse);
            }

            if (ModelState.IsValid)
            {
                var userName = User.Identity?.Name;
                if(string.IsNullOrEmpty(userName))
                {
                    return Unauthorized();
                }

                var user = _context.Users.FirstOrDefault(u => u.Name == userName);
                if (user is null)
                {
                    return NotFound($"Benutzer '{userName}' existiert nicht in der Datenbank.");
                }

                entryCreateResponse.UserId = user.Id;

                _context.Entries.Add(_entryMapper.Map(entryCreateResponse));
                _context.SaveChanges();
                return RedirectToAction("Index", "Entry");
            }
            else
            {
                return View(entryCreateResponse);
            }


        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            SetViewData();
            var entry = _context.Entries.FirstOrDefault(e => e.Id == id);
            if (entry == null)
            {
                return NotFound();
            }
            EntryEditRequest entryEditRequest = _entryMapper.MapEntryEditRequest(entry);
            return View(entryEditRequest);
        }

        [HttpPost]
        public IActionResult Edit(EntryEditRequest entryEditRequest)
        {
            SetViewData();
            if (ModelState.IsValid)
            {
                var entry = _context.Entries.FirstOrDefault(e => e.Id == entryEditRequest.Id);
                if (entry == null)
                {
                    return NotFound();
                }
                //entryViewModel.UserId = _context.Users.FirstOrDefault(u => u.Name == User.Identity.Name).Id;
                _entryMapper.Map(entry, entryEditRequest);
                _context.SaveChanges();
            }
            return RedirectToAction("Index", "Entry");
        }

        public IActionResult Delete(int id)
        {
            var entry = _context.Entries.FirstOrDefault(e => e.Id == id);
            if (entry == null)
            {
                return NotFound();
            }
            _context.Entries.Remove(entry);
            _context.SaveChanges();
            return RedirectToAction("Index", "Entry");
        }

        public IActionResult Details(int id)
        {
            var entry = _context.Entries.Include(c => c.Category).FirstOrDefault(e => e.Id == id);
            if (entry == null)
            {
                return NotFound();
            }
            var entryDetailResponse = _entryMapper.MapEntryDetailResponse(entry);
            return View(entryDetailResponse);
        }

        [HttpPost]
        public IActionResult Create(EntryCreateRequest request)
        {
            EntryCreateResponse entryCreateResponse = _entryService.GetProductInfosByBarcode(request.Barcode);

            int? selectedCategoryId = null;

            // Match the selected category from the request with the categories in the database
            bool isBeverage = entryCreateResponse.Categories?
                            .Any(c => c.Value?.Contains("beverages", StringComparison.OrdinalIgnoreCase) == true) ?? false;

            string targetCaption = isBeverage ? "Trinken" : "Essen";

            // Sucht die Kategorie und bricht sofort mit Exception ab, wenn sie in der DB fehlt
            var category = _context.Categories.FirstOrDefault(c => c.Caption == targetCaption)
                ?? throw new InvalidOperationException($"Kritischer Datenfehler: Pflicht-Kategorie '{targetCaption}' fehlt in der Datenbank.");

            entryCreateResponse.CategoryId = category.Id;

            entryCreateResponse.Categories = new SelectList(_context.Categories.ToList(), "Id", "Caption", selectedCategoryId);

            //return View("~/Views/Entry/Create.cshtml", entryCreateRequest);
            ModelState.Clear();
            return View(entryCreateResponse);
        }

        private void SetViewData()
        {
            var categories = _context.Categories.ToList();
            ViewData["Categories"] = categories;
        }
    }
}

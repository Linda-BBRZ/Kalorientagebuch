using Kalorientagebuch.Models.Responses;

namespace Kalorientagebuch.Interfaces
{
    public interface IEntryService
    {
        public EntryCreateResponse GetProductInfosByBarcode(string barcode);

    }
}

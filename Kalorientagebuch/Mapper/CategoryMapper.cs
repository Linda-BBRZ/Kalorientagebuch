using Kalorientagebuch.Interfaces;
using Kalorientagebuch.Models;
using Kalorientagebuch.Viewmodels;

namespace Kalorientagebuch.Mapper
{
    public class CategoryMapper : ICategoryMapper
    {
        public Category Map(CategoryCreateRequest request)
        {
            Category category = new Category();
            category.Caption = request.Caption;
            category.CategoryTypeId = request.CategoryTypeId;
            category.Color = request.Color?.TrimStart('#');
            return category;
        }

        public CategoryViewModel Map(Category category)
        {
            CategoryViewModel categoryViewModel = new CategoryViewModel
            {
                Id = category.Id,
                Caption = category.Caption,
                CategoryTypeId = category.CategoryTypeId,
                Color = "#" + category.Color
            };
            return categoryViewModel;
        }

        public void Map(CategoryViewModel categoryViewModel, Category category)
        {
            category.Id = categoryViewModel.Id;
            category.Caption = categoryViewModel.Caption;
            category.CategoryTypeId = categoryViewModel.CategoryTypeId;
            category.Color = categoryViewModel.Color?.TrimStart('#');
        }

        public IndexItemCategoryViewModel MapIndexItemCategoryViewModel(Category category)
        {
            IndexItemCategoryViewModel indexItemCategoryViewModel = new IndexItemCategoryViewModel();

            indexItemCategoryViewModel.Id = category.Id;
            indexItemCategoryViewModel.Caption = category.Caption;
            indexItemCategoryViewModel.Color = category.Color;
            indexItemCategoryViewModel.CategoryTypeCaption = category.CategoryType?.Caption;
            indexItemCategoryViewModel.Color = "#" + category.Color;

            return indexItemCategoryViewModel;
        }
    }
}

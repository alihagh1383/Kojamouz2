using Kojamouz.Domain.Category.ValueObjects;

namespace Kojamouz.Domain.Category
{
    public class CategoryModel
    {
        private CategoryModel() { }
        private CategoryModel(CategoryId id, CategoryName name, Guid owner)
        { Id = id; Name = name; Owner = owner; }

        public Guid Owner { get; private set; }
        public CategoryId Id { get; private set; }
        public CategoryName Name { get; private set; }
        public IReadOnlyCollection<CategoryId> SubCategories { get; private set; } = [];
        public CategoryImage Image { get; private set; } = CategoryImage.CreateEmpty();

        public static CategoryModel Create(
            CategoryName name,
            CategoryId id,
            CategoryImage image,
            Guid owner)
        {
            if (owner == Guid.Empty) throw new CategoryOwnerIsEmpty();
            return new CategoryModel(id, name, owner) { Image = image };
        }
        public async Task AddSubCategory(CategoryModel category, ICategoryRepo categoryRepo, CancellationToken cancellationToken)
        {
            if (!await categoryRepo.ExistAsync(category.Id, cancellationToken))
                await categoryRepo.AddAsync(category, cancellationToken);
            await categoryRepo.AddSubCategoryAsync(Id, category, cancellationToken);
        }
    }
}

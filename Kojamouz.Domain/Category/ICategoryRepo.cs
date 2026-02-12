using Kojamouz.Domain.Category.ValueObjects;

namespace Kojamouz.Domain.Category
{
    public interface ICategoryRepo
    {
        public Task<CategoryModel?> GetAsync(CategoryId id, CancellationToken cancellationToken);
        public Task AddAsync(CategoryModel model, CancellationToken cancellationToken);
        public Task AddSubCategoryAsync(CategoryId id, CategoryModel model, CancellationToken cancellationToken);
        public Task<bool> ExistAsync(CategoryId id, CancellationToken cancellationToken);
        public Task<IEnumerable<CategoryModel>> GetAllAsync(int page, int count, CancellationToken cancellationToken);
        public Task SaveChange();
    }
}

using Kojamouz.Domain.Category;
using Kojamouz.Domain.Category.ValueObjects;
using MongoDB.Driver;

namespace Kojamouz.Infra
{
    public class CategoryRepo(IMongoDatabase database) : ICategoryRepo
    {
        readonly IMongoCollection<CategoryModel> models = database.GetCollection<CategoryModel>("Categories");


        public async Task AddAsync(CategoryModel model, CancellationToken cancellationToken) =>
            await models.InsertOneAsync(model, new(), cancellationToken);

        public async Task AddSubCategoryAsync(CategoryId id, CategoryModel model, CancellationToken cancellationToken) =>
            await models.UpdateOneAsync(p => p.Id == id, Builders<CategoryModel>.Update.AddToSet(p => p.SubCategories, model.Id), cancellationToken: cancellationToken);

        public async Task<bool> ExistAsync(CategoryId id, CancellationToken cancellationToken) =>
            await models.Find(p => p.Id == id).AnyAsync(cancellationToken);

        public async Task<IEnumerable<CategoryModel>> GetAllAsync(int page, int count, CancellationToken cancellationToken) =>
            await models.Find(Builders<CategoryModel>.Filter.Empty).Skip(page * count).Limit(count).ToListAsync(cancellationToken);

        public async Task<CategoryModel?> GetAsync(CategoryId id, CancellationToken cancellationToken) =>
            await models.Find(p => p.Id == id).FirstOrDefaultAsync(cancellationToken);

        public Task SaveChange() => Task.CompletedTask;
    }
}
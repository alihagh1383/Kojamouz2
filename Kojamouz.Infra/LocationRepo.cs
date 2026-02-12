using Kojamouz.Domain.Location;
using Kojamouz.Domain.Location.ValueObjects;
using MongoDB.Driver;

namespace Kojamouz.Infra
{
    public class LocationRepo(IMongoDatabase database) : ILocationRepo
    {
        readonly IMongoCollection<LocationModel> models = database.GetCollection<LocationModel>("Locations");


        public async Task AddAsync(LocationModel model, CancellationToken cancellationToken)
            => await models.InsertOneAsync(model, new(), cancellationToken);

        public async Task AddSubCategoryAsync(LocationId id, LocationModel model, CancellationToken cancellationToken)
            => await models.UpdateOneAsync(p => p.Id == id, Builders<LocationModel>.Update.AddToSet(p => p.SubLocations, model.Id), cancellationToken: cancellationToken);


        public async Task<bool> ExistAsync(LocationId id, CancellationToken cancellationToken)
            => await models.Find(p => p.Id == id).AnyAsync(cancellationToken);

        public async Task<IEnumerable<LocationModel>> GetAllAsync(int page, int count, CancellationToken cancellationToken)
            => await models.Find(Builders<LocationModel>.Filter.Empty).Skip(page * count).Limit(count).ToListAsync(cancellationToken);

        public async Task<LocationModel?> GetAsync(LocationId id, CancellationToken cancellationToken)
            => await models.Find(p => p.Id == id).FirstOrDefaultAsync(cancellationToken);

        public Task SaveChange() => Task.CompletedTask;
    }
}
using Kojamouz.Domain.Location.ValueObjects;

namespace Kojamouz.Domain.Location
{
    public interface ILocationRepo
    {
        public Task AddAsync(LocationModel model, CancellationToken cancellationToken);
        public Task AddSubCategoryAsync(LocationId id, LocationModel model, CancellationToken cancellationToken);
        public Task<LocationModel?> GetAsync(LocationId id, CancellationToken cancellationToken);
        public Task<bool> ExistAsync(LocationId id, CancellationToken cancellationToken);
        public Task<IEnumerable<LocationModel>> GetAllAsync(int page, int count, CancellationToken cancellationToken);
        public Task SaveChange();
    }
}

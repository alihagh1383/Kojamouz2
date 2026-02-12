using Kojamouz.Domain.Location.ValueObjects;

namespace Kojamouz.Domain.Location
{
    public class LocationModel
    {
        private LocationModel() { }
        private LocationModel(LocationId id, LocationName name, Guid owner)
        { Id = id; Name = name; Owner = owner; }

        public Guid Owner { get; set; }
        public LocationId Id { get; private set; }
        public LocationName Name { get; set; }
        public IReadOnlyCollection<LocationId> SubLocations { get; private set; } = [];
        public LocationPoint Point { get; set; }
        public Guid id
        {
            get => Id.Value;
            private set { Id = LocationId.TryCreate(value); }
        }
        public static LocationModel Create(
          LocationName name,
          LocationId id,
          LocationPoint point,
          Guid owner)
        {
            //Todo
            return new LocationModel(id, name, owner) { Point = point };
        }
        public async Task AddSubLocation(LocationModel category, ILocationRepo locationRepo, CancellationToken cancellationToken)
        {
            if (!await locationRepo.ExistAsync(category.Id, cancellationToken))
                await locationRepo.AddAsync(category, cancellationToken);
            await locationRepo.AddSubCategoryAsync(Id, category, cancellationToken);
        }
    }
}

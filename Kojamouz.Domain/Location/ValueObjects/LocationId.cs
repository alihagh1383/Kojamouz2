using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Location.ValueObjects
{
    public class LocationId : NonNullValueObject
    {
        public Guid Value { get; private set; }
        private LocationId() { }
        private LocationId(Guid value) { Value = value; }
        public static LocationId TryCreate(string value)
        {
            //Todo
            _ = Guid.TryParse(value, out Guid g);
            return new LocationId(g);
        }
        public static LocationId TryCreate(Guid value)
        {
            //Todo
            return new LocationId(value);
        }

        public static LocationId Create() => TryCreate(Guid.CreateVersion7());
        public override string ToString() => Value.ToString("N");

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

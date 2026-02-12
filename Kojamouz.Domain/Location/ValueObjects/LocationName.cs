using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Location.ValueObjects
{
    public class LocationName : NonNullValueObject
    {
        public string Value { get; private set; } = null!;
        private LocationName() { }
        private LocationName(string value) { Value = value; }

        public static LocationName TryCreate(string name)
        {
            //Todo
            return new LocationName(name);
        }


        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
        public override string ToString()
        {
            return Value.ToString();
        }
        public static implicit operator LocationName(string value) { return new LocationName(value); }
        public static explicit operator string(LocationName value) { return value.Value; }

    }
}

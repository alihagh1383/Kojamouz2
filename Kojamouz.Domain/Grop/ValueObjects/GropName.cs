using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Grop.ValueObjects
{
    public class GropName : NonNullValueObject
    {
        public string Value { get; private set; } = null!;
        private GropName() { }
        private GropName(string value) { Value = value; }

        public static GropName TryCreate(string name)
        {
            //Todo
            return new GropName(name);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }

        public static implicit operator GropName(string value) { return new GropName(value); }
        public static explicit operator string(GropName value) { return value.Value; }
    }
}

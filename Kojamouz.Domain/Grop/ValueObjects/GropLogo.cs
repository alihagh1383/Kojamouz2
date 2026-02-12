using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Grop.ValueObjects
{
    public class GropLogo : NonNullValueObject
    {
        public string Value { get; private set; }

        private GropLogo() { }
        private GropLogo(string value) => Value = value;

        public static GropLogo TryCreate(string value)
        {
            if (string.IsNullOrEmpty(value)) return null;

            return new GropLogo(value);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}


using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Transients.ValueObjects
{
    public class TransintsTo : NonNullValueObject
    {
        public string Value { get; private set; } = null!;
        private TransintsTo() { }
        private TransintsTo(string value) { Value = value; }

        public static TransintsTo TryCreate(string name)
        {
            //Todo
            return new TransintsTo(name);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }

        public static implicit operator TransintsTo(string value) { return new TransintsTo(value); }
        public static explicit operator string(TransintsTo value) { return value.Value; }
    }
}

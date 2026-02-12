
using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Transients.ValueObjects
{
    public class TransintsFrom : NonNullValueObject
    {
        public string Value { get; private set; } = null!;
        private TransintsFrom() { }
        private TransintsFrom(string value) { Value = value; }

        public static TransintsFrom TryCreate(string name)
        {
            //Todo
            return new TransintsFrom(name);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }

        public static implicit operator TransintsFrom(string value) { return new TransintsFrom(value); }
        public static explicit operator string(TransintsFrom value) { return value.Value; }
    }
}

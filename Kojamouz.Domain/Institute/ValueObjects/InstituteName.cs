using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Institute.ValueObjects
{
    public class InstituteName : NonNullValueObject
    {
        public string Value { get; private set; } = null!;
        private InstituteName() { }
        private InstituteName(string value) { Value = value; }

        public static InstituteName TryCreate(string name)
        {
            //Todo
            return new InstituteName(name);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }

        public static implicit operator InstituteName(string value) { return new InstituteName(value); }
        public static explicit operator string(InstituteName value) { return value.Value; }
    }
}

using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Category.ValueObjects
{
    public class CategoryName : NonNullValueObject
    {
        public string Value { get; private set; } = null!;
        private CategoryName() { }
        private CategoryName(string value) { Value = value; }

        public static CategoryName TryCreate(string name)
        {
            //Todo
            return new CategoryName(name);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
        public override string ToString()
        {
            return Value.ToString();
        }
        public static implicit operator CategoryName(string value) { return new CategoryName(value); }
        public static explicit operator string(CategoryName value) { return value.Value; }
    }
}

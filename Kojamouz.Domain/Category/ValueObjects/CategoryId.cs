using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Category.ValueObjects
{
    public class CategoryId : NonNullValueObject
    {
        public Guid Value { get; private set; }
        private CategoryId() { }
        private CategoryId(Guid value) { Value = value; }
        public static CategoryId TryCreate(string value)
        {
            //Todo
            _ = Guid.TryParse(value, out Guid g);
            return new CategoryId(g);
        }
        public static CategoryId TryCreate(Guid value)
        {
            //Todo
            return new CategoryId(value);
        }

        public static CategoryId Create() => TryCreate(Guid.CreateVersion7());
        public override string ToString() => Value.ToString("N");

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

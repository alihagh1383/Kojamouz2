
using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Transients.ValueObjects
{
    public class TransintsId : NullableValueObject<TransintsId>
    {
        public Guid Value { get; private set; }
        private TransintsId() { }
        private TransintsId(Guid value) { Value = value; }
        public static TransintsId TryCreate(string value)
        {
            //Todo
            _ = Guid.TryParse(value, out Guid g);
            return new TransintsId(g);
        }
        public static TransintsId TryCreate(Guid value)
        {
            //Todo
            return new TransintsId(value);
        }
        public static TransintsId Create() => TryCreate(Guid.CreateVersion7());
        public override string ToString() => Value.ToString("N");

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

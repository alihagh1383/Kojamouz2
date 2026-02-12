using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Grop.ValueObjects
{
    public class GropId : NonNullValueObject
    {
        public Guid Value { get; private set; }
        private GropId() { }
        private GropId(Guid value) { Value = value; }
        public static GropId TryCreate(string value)
        {
            //Todo
            _ = Guid.TryParse(value, out Guid g);
            return new GropId(g);
        }
        public static GropId TryCreate(Guid value)
        {
            //Todo
            return new GropId(value);
        }

        public static GropId Create() => TryCreate(Guid.CreateVersion7());
        public override string ToString() => Value.ToString("N");

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

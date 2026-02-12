using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Institute.ValueObjects
{
    public class InstituteId : NonNullValueObject
    {
        public Guid Value { get; private set; }
        private InstituteId() { }
        private InstituteId(Guid value) { Value = value; }
        public static InstituteId TryCreate(string value)
        {
            //Todo
            _ = Guid.TryParse(value, out Guid g);
            return new InstituteId(g);
        }
        public static InstituteId TryCreate(Guid value)
        {
            //Todo
            return new InstituteId(value);
        }

        public static InstituteId Create() => TryCreate(Guid.CreateVersion7());
        public override string ToString() => Value.ToString("N");

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

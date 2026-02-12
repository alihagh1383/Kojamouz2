using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Course.ValueObjects
{
    public class CourseName : NonNullValueObject
    {
        public string Value { get; private set; } = null!;
        private CourseName() { }
        private CourseName(string value) { Value = value; }

        public static CourseName TryCreate(string name)
        {
            //Todo
            return new CourseName(name);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString()
        {
            return Value;
        }
        public static implicit operator CourseName(string value) { return new CourseName(value); }
        public static explicit operator string(CourseName value) { return value.Value; }
    }
}

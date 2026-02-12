using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Course.ValueObjects
{
    public class CourseId : NonNullValueObject
    {
        public Guid Value { get; private set; }
        private CourseId() { }
        private CourseId(Guid value) { Value = value; }
        public static CourseId TryCreate(string value)
        {
            //Todo
            _ = Guid.TryParse(value, out Guid g);
            return new CourseId(g);
        }
        public static CourseId TryCreate(Guid value)
        {
            //Todo
            return new CourseId(value);
        }

        public static CourseId Create() => TryCreate(Guid.CreateVersion7());
        public override string ToString() => Value.ToString("N");

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

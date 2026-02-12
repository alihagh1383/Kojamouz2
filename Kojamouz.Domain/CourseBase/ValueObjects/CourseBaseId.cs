using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.CourseBase.ValueObjects
{
    public class CourseBaseId : NonNullValueObject
    {
        public Guid Value { get; private set; }
        private CourseBaseId() { }
        private CourseBaseId(Guid value) { Value = value; }
        public static CourseBaseId TryCreate(string value)
        {
            //Todo
            _ = Guid.TryParse(value, out Guid g);
            return new CourseBaseId(g);
        }
        public static CourseBaseId TryCreate(Guid value)
        {
            //Todo
            return new CourseBaseId(value);
        }

        public static CourseBaseId Create() => TryCreate(Guid.CreateVersion7());
        public override string ToString() => Value.ToString("N");

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.CourseBase.ValueObjects
{
    public class CourseBaseName : NonNullValueObject
    {
        public string Value { get; private set; } = null!;
        private CourseBaseName() { }
        private CourseBaseName(string value) { Value = value; }

        public static CourseBaseName TryCreate(string name)
        {
            //Todo
            return new CourseBaseName(name);
        }


        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }

        public static implicit operator CourseBaseName(string value) { return new CourseBaseName(value); }
        public static explicit operator string(CourseBaseName value) { return value.Value; }

    }
}

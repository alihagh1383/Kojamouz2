using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.UserCourse.ValueObjects
{
    public class UserCourseId : NonNullValueObject
    {
        public Guid Value { get; private set; }
        private UserCourseId() { }
        private UserCourseId(Guid value) { Value = value; }
        public static UserCourseId TryCreate(string value)
        {
            //Todo
            _ = Guid.TryParse(value, out Guid g);
            return new UserCourseId(g);
        }
        public static UserCourseId TryCreate(Guid value)
        {
            //Todo
            return new UserCourseId(value);
        }

        public static UserCourseId Create() => TryCreate(Guid.CreateVersion7());
        public override string ToString() => Value.ToString("N");
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.UserCourse.ValueObjects
{
    public class UserCourseInsVerify : NonNullValueObject
    {
        public bool Value { get; private set; } = false;
        private UserCourseInsVerify() { }
        private UserCourseInsVerify(bool insVerify) => Value = insVerify;

        public static UserCourseInsVerify TryCreate(bool insVerify)
        {
            //Todo
            return new UserCourseInsVerify(insVerify);
        }
        public void Set()
        {
            this.Value = !this.Value;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

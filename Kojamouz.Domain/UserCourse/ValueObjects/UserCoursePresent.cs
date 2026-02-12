using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.UserCourse.ValueObjects
{
    public class UserCoursePresent : NonNullValueObject
    {
        public KeyValuePair<DateTime, bool> Value { get; private set; }

        public UserCoursePresent() { }
        private UserCoursePresent(ref KeyValuePair<DateTime, bool> value) => Value = value;

        public static UserCoursePresent TryCreate(DateTime date, bool present)
        {
            if (date == default(DateTime)) return null;
            if (date > DateTime.UtcNow.AddDays(-1)) return null;

            KeyValuePair<DateTime, bool> value = new(date, present);
            return new UserCoursePresent(ref value);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

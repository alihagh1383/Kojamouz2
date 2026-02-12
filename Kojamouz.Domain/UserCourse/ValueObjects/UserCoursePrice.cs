using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.UserCourse.ValueObjects
{
    public class UserCoursePrice : NonNullValueObject
    {
        public double Value { get; private set; }
        private UserCoursePrice() { }
        private UserCoursePrice(double price) => Value = price;

        public static UserCoursePrice TryCreate(double price)
        {
            //Todo
            return new UserCoursePrice(price);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

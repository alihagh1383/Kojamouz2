using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Course.ValueObjects
{
    public class CoursePrice : NonNullValueObject
    {
        public double Value { get; private set; }
        private CoursePrice() { }
        private CoursePrice(double price) { Value = price; }

        public static CoursePrice TryCreate(double price)
        {
            //Todo
            return new CoursePrice(price);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString()
        {
            return Value.ToString();
        }
    }
}

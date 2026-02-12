
using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Transients.ValueObjects
{
    public class TransientsTime : NonNullValueObject
    {
        public DateTime Value { get; private set; }
        private TransientsTime() { }
        private TransientsTime(DateTime time) => Value = time;

        public static TransientsTime TryCreate(DateTime time)
        {
            //Todo
            return new TransientsTime(time);
        }
        public static TransientsTime Create() => TryCreate(DateTime.UtcNow);

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

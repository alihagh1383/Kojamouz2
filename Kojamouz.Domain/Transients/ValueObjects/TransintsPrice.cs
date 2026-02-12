
using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Transients.ValueObjects
{
    public class TransintsPrice : NonNullValueObject
    {
        public double Value { get; private set; }
        private TransintsPrice() { }
        private TransintsPrice(double price) => Value = price;

        public static TransintsPrice TryCreate(double price)
        {
            //Todo
            return new TransintsPrice(price);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.ShopingCard.ValueObjects
{
    public class PreInvoiceIsPayed : NonNullValueObject
    {
        public bool Value { get; private set; } = false;

        private PreInvoiceIsPayed() { }
        private PreInvoiceIsPayed(bool isPayed)
        {
            Value = isPayed;
        }

        public static PreInvoiceIsPayed TryCreate(bool isPayed)
        {
            //Todo
            return new PreInvoiceIsPayed(isPayed);
        }
        public void Set() => this.Value = !this.Value;

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.ShopingCard.ValueObjects
{
    public class PreInvoiceId : NonNullValueObject
    {
        public Guid Value { get; private set; }
        private PreInvoiceId() { }
        private PreInvoiceId(Guid value) { Value = value; }
        public static PreInvoiceId TryCreate(string value)
        {
            //Todo
            _ = Guid.TryParse(value, out Guid g);
            return new PreInvoiceId(g);
        }
        public static PreInvoiceId TryCreate(Guid value)
        {
            //Todo
            return new PreInvoiceId(value);
        }

        public static PreInvoiceId Create() => TryCreate(Guid.CreateVersion7());
        public override string ToString() => Value.ToString("N");

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

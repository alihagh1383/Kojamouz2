using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Wallet.ValueObjects
{
    public class WalletId : NonNullValueObject
    {
        public Guid Value { get; private set; }
        private WalletId() { }
        private WalletId(Guid value) { Value = value; }
        public static WalletId TryCreate(string value)
        {
            //Todo
            _ = Guid.TryParse(value, out Guid g);
            return new WalletId(g);
        }
        public static WalletId TryCreate(Guid value)
        {
            //Todo
            return new WalletId(value);
        }

        public static WalletId Create() => TryCreate(Guid.CreateVersion7());
        public override string ToString() => Value.ToString("N");


        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

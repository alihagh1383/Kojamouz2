using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Wallet.ValueObjects
{
    public class WalletAmoute : NonNullValueObject
    {
        public Double Value { get; private set; } = 0;
        private WalletAmoute() { }
        private WalletAmoute(double price) => Value = price;

        public static WalletAmoute TryCreate(double price)
        {
            //Todo
            return new WalletAmoute(price);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

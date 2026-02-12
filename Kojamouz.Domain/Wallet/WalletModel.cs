using Kojamouz.Domain.Transients.ValueObjects;
using Kojamouz.Domain.Wallet.ValueObjects;

namespace Kojamouz.Domain.Wallet
{
    public class WalletModel
    {
        private WalletModel() { }
        public WalletId Id { get; private set; }
        public Guid User { get; private set; }
        public IReadOnlyCollection<TransintsId> TransintsId { get; private set; } = [];
        public WalletAmoute Amoute { get; private set; }
        public Guid id
        {
            get => Id.Value;
            private set { Id = WalletId.TryCreate(value); }
        }
        private WalletModel(WalletId id, Guid user, WalletAmoute amoute)
        { Id = id; User = user; Amoute = amoute; }

        public static WalletModel TryCreate(WalletId id, Guid user, WalletAmoute amoute)
            => new(id, user, amoute);
        public void AddTransintsId(TransintsId id)
        {
            List<TransintsId> list = TransintsId?.ToList() ?? [];
            list.Add(id);
            TransintsId = list.AsReadOnly();
        }
    }
}

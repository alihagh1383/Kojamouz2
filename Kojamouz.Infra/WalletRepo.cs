using Kojamouz.Domain.Wallet;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.Infra
{
    public class WalletRepo(IMongoDatabase database) : IWalletRepo
    {
        readonly IMongoCollection<WalletModel> models = database.GetCollection<WalletModel>("Wallets");
    }
}

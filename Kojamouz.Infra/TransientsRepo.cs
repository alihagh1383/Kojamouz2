using Kojamouz.Domain.Transients;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.Infra
{
    public class TransientsRepo(IMongoDatabase database) : ITransientsRepo
    {
        readonly IMongoCollection<TransientsModel> models = database.GetCollection<TransientsModel>("Transients");
    }
}

using Kojamouz.Domain.Category;
using Kojamouz.Domain.Grop;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.Infra
{
    public class GropRepo(IMongoDatabase database): IGropRepo
    {
        readonly IMongoCollection<GropModel> models = database.GetCollection<GropModel>("Grpos");
    }
}

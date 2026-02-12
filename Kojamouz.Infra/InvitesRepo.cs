using Kojamouz.Domain.Invites;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.Infra
{
    public class InvitesRepo(IMongoDatabase database): IInvitesRepo
    {
        readonly IMongoCollection<InvitesModel> models = database.GetCollection<InvitesModel>("Invites");
    }
}

using Kojamouz.Domain.Chat;
using Kojamouz.Domain.Course;
using Kojamouz.Domain.Course.ValueObjects;
using Kojamouz.Domain.ShopingCard;
using Kojamouz.Domain.ShopingCard.ValueObjects;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.Infra
{
    public class PreInvoiceRepo(IMongoDatabase database) : IPreInvoiceRepo
    {
        readonly IMongoCollection<PreInvoiceModel> models = database.GetCollection<PreInvoiceModel>("PreInvoices");

        public async Task AddAsync(PreInvoiceModel model, CancellationToken cancellationToken) =>
          await models.InsertOneAsync(model, new(), cancellationToken);

        public async Task<PreInvoiceModel?> GetAsync(Guid userId, PreInvoiceId shopingCardId, CancellationToken cancellationToken)
            => await models.Find(pr => pr.User == userId && pr.Id == shopingCardId).FirstOrDefaultAsync(cancellationToken);

        public async Task<PreInvoiceModel?> GetAsync(Guid userId, CancellationToken cancellationToken)
            => await models.Find(pr => pr.User == userId && pr.IsPayed.Value == false).FirstOrDefaultAsync(cancellationToken);

        public async Task DeleteCourse(PreInvoiceId shopingCardId, CancellationToken cancellationToken)
            => await models.DeleteOneAsync(Builders<PreInvoiceModel>.Filter.Eq(pr => pr.Id, shopingCardId), cancellationToken: cancellationToken);

        public async Task<ICollection<PreInvoiceModel>> GetAllAsync(Guid userId, CancellationToken cancellationToken)
             => await models.Find(pr => pr.User == userId).ToListAsync(cancellationToken);
    }
}

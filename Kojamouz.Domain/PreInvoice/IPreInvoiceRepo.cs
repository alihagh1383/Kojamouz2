using Kojamouz.Domain.Course.ValueObjects;
using Kojamouz.Domain.ShopingCard.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.Domain.ShopingCard
{
    public interface IPreInvoiceRepo
    {
        public Task<PreInvoiceModel?> GetAsync(Guid userId, PreInvoiceId shopingCardId, CancellationToken cancellationToken);
        public Task<PreInvoiceModel?> GetAsync(Guid userId, CancellationToken cancellationToken);
        public Task<ICollection<PreInvoiceModel>> GetAllAsync(Guid userId, CancellationToken cancellationToken);
        public Task AddAsync(PreInvoiceModel model, CancellationToken cancellationToken);
        public Task DeleteCourse(PreInvoiceId shopingCardId, CancellationToken cancellationToken);
    }
}

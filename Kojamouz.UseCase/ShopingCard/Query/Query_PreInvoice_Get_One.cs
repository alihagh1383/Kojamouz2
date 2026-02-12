using Kojamouz.Domain.Course;
using Kojamouz.Domain.ShopingCard;
using Kojamouz.Domain.ShopingCard.ValueObjects;
using Kojamouz.UseCase._Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.UseCase.ShopingCard.Query
{
    public record QueryPreInvoiceGetOne
        (
        string UserId,
        string PreInvoiceId
        ) : IRequest<QueryPreInvoiceGetOneDto>;

    public class QueryPreInvoiceGetOneHandler(UserHasRole userHasRole, IPreInvoiceRepo PreInvoiceRepo) : IRequestHandler<QueryPreInvoiceGetOne, QueryPreInvoiceGetOneDto>
    {
        public async Task<QueryPreInvoiceGetOneDto> Request(QueryPreInvoiceGetOne request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            if (!await userHasRole.ValidUser(userId, ctx))
                throw new UserNotValid();

            PreInvoiceId PreInvoiceId = PreInvoiceId.TryCreate(request.PreInvoiceId);
            if (await PreInvoiceRepo.GetAsync(userId, PreInvoiceId, ctx) is not { } PreInvoice)
                throw new PreInvoiceNotExist();

            return new QueryPreInvoiceGetOneDto
                (
                PreInvoice.IsPayed.Value,
               new KeyValuePair<string, double>(PreInvoice.CoursesId.ToString(), PreInvoice.CoursePrice.Value),
                PreInvoice.TransintsId.ToString()
                );

        }
    }

    public record QueryPreInvoiceGetOneDto
        (
        bool IsPay,
         KeyValuePair<string, double> CourseByPrice,
        string TransintsId
        );
}

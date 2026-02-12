using Kojamouz.Domain.Course;
using Kojamouz.Domain.ShopingCard;
using Kojamouz.UseCase._Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Kojamouz.UseCase.ShopingCard.Query
{
    public record QueryPreInvoiceGetList
        (
        string UserId,
        string PreInvoiceId
        ) : IRequest<QueryPreInvoiceGetListDto>;

    public class QueryPreInvoiceGetListHandler(UserHasRole userHasRole, IPreInvoiceRepo PreInvoiceRepo) : IRequestHandler<QueryPreInvoiceGetList, QueryPreInvoiceGetListDto>
    {
        public async Task<QueryPreInvoiceGetListDto> Request(QueryPreInvoiceGetList request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            if (!await userHasRole.ValidUser(userId, ctx))
                throw new UserNotValid();

            ICollection<PreInvoiceModel> PreInvoices = await PreInvoiceRepo.GetAllAsync(userId, ctx);

            return
                new QueryPreInvoiceGetListDto
                (
                   [..
                      PreInvoices.Select
                         (
                             pr =>
                                new QueryPreInvoiceGetListDtoItem
                                (
                                  pr.IsPayed.Value,
                                  new KeyValuePair<string, double>(pr.CoursesId.ToString(), pr.CoursePrice.Value),
                                  pr.TransintsId.ToString()
                                )

                         )
                    ]
                )
                ;

        }
    }

    public record QueryPreInvoiceGetListDto
        (
        ICollection<QueryPreInvoiceGetListDtoItem> ShopingCards
        );
    public record QueryPreInvoiceGetListDtoItem
        (
        bool IsPay,
        KeyValuePair<string, double> CourseByPrice,
        string TransintsId
        );
}

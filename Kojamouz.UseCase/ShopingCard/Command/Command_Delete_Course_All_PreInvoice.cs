using Kojamouz.Domain.Course;
using Kojamouz.Domain.Course.ValueObjects;
using Kojamouz.Domain.ShopingCard;
using Kojamouz.UseCase._Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.UseCase.ShopingCard.Command
{
    public record CommandDeleteCoursePreInvoice
        (
        string UserId
        ) : IRequest;
    public class CommandDeleteCourseAllPreInvoiceHandler(UserHasRole userHasRole, IPreInvoiceRepo PreInvoiceRepo) : IRequestHandler<CommandDeleteCoursePreInvoice>
    {
        async Task IRequestHandler<CommandDeleteCoursePreInvoice>.Request(CommandDeleteCoursePreInvoice request, CancellationToken ctx)
        {
            Guid userId = Guid.Parse(request.UserId);
            if (!await userHasRole.ValidUser(userId, ctx))
                throw new UserNotValid();

            if (await PreInvoiceRepo.GetAsync(userId, ctx) is { } PreInvoice)
                await PreInvoiceRepo.DeleteCourse(PreInvoice.Id, ctx);
        }
    }
}

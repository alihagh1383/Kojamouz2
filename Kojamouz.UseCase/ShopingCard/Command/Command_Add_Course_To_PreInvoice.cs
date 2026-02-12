

using Kojamouz.Domain.Course;
using Kojamouz.Domain.Course.ValueObjects;
using Kojamouz.Domain.ShopingCard;
using Kojamouz.Domain.ShopingCard.ValueObjects;
using Kojamouz.UseCase._Base;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Kojamouz.UseCase.ShopingCard.Command
{
    public record CommandAddCourseToPreInvoice
        (
        string UserId,
        string CourseId
        ) : IRequest;

    public class CommandAddCourseToPreInvoiceHandler(UserHasRole userHasRole, IPreInvoiceRepo PreInvoiceRepo, ICourseRepo courseRepo) : IRequestHandler<CommandAddCourseToPreInvoice>
    {
        public async Task Request(CommandAddCourseToPreInvoice request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            if (!await userHasRole.ValidUser(userId, ctx))
                throw new UserNotValid();

            CourseId courseId = CourseId.TryCreate(Guid.Parse(request.CourseId));
            CourseModel course = await courseRepo.Get(courseId, ctx) ?? throw new CourseNotExist();

            PreInvoiceId id = PreInvoiceId.Create();
            PreInvoiceModel NewshopingCard = PreInvoiceModel.Create(id, userId, course.Id, course.Price);
            await PreInvoiceRepo.AddAsync(NewshopingCard, ctx);

        }
    }
}

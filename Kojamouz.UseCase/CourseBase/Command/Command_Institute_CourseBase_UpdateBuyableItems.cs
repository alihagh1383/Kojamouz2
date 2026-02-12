using Kojamouz.Domain.CourseBase;
using Kojamouz.Domain.CourseBase.ValueObjects;
using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.CourseBase.Command
{
    public record CommandInstituteCourseBaseUpdateBuyableItems
        (string UserId, string InstituteId, string CourseBaseId, Dictionary<string, int> Items)
        : IRequest;
    public class CommandInstituteCourseBaseUpdateBuyableItemsHandler
        (UserHasRole userHasRole, IInstituteRepo instituteRepo, ICourseBaseRepo courseBaseRepo)
        : IRequestHandler<CommandInstituteCourseBaseUpdateBuyableItems>
    {
        public async Task Request(CommandInstituteCourseBaseUpdateBuyableItems request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            InstituteId InsId = InstituteId.TryCreate(request.InstituteId);
            CourseBaseId courseBaseId = CourseBaseId.TryCreate(request.CourseBaseId);
            InstituteModel institute = await instituteRepo.GetInstitute(InsId, ctx) ?? throw new InstituteNotExist();
            if (!userHasRole.AddCourseBase(userId, institute)) throw new UserNotInRole();
            CourseBaseModel courseBase = await courseBaseRepo.GetAsync(courseBaseId, ctx) ?? throw new CourseBaseNotExist();
            if (courseBase.InsId != InsId) throw new UserNotInRole();
            CourseBaseBuyableItems items = new();
            foreach (KeyValuePair<string, int> item in request.Items.ToArray()) items.AddItems(item.Key, item.Value);
            await courseBase.UpdateBuyableItems(items, courseBaseRepo, ctx);
            await courseBaseRepo.SaveChange();
        }
    }
}

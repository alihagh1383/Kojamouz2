using Kojamouz.Domain.CourseBase;
using Kojamouz.Domain.CourseBase.ValueObjects;
using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.CourseBase.Command
{
    public record CommandInstituteCourseBaseUpdateAccessories
        (string UserId, string InstituteId, string CourseBaseId, string[] Accessories)
        : IRequest;
    public class CommandInstituteCourseBaseUpdateAccessoriesHandler
        (UserHasRole userHasRole, IInstituteRepo instituteRepo, ICourseBaseRepo courseBaseRepo)
        : IRequestHandler<CommandInstituteCourseBaseUpdateAccessories>
    {
        public async Task Request(CommandInstituteCourseBaseUpdateAccessories request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            InstituteId InsId = InstituteId.TryCreate(request.InstituteId);
            CourseBaseId courseBaseId = CourseBaseId.TryCreate(request.CourseBaseId);
            InstituteModel institute = await instituteRepo.GetInstitute(InsId, ctx) ?? throw new InstituteNotExist();
            if (!userHasRole.AddCourseBase(userId, institute)) throw new UserNotInRole();
            CourseBaseModel courseBase = await courseBaseRepo.GetAsync(courseBaseId, ctx) ?? throw new CourseBaseNotExist();
            if (courseBase.InsId != InsId) throw new UserNotInRole();
            CourseBaseAccessories accessories = new();
            foreach (string accessor in request.Accessories) accessories.AddAccessory(accessor);
            await courseBase.UpdateAccessories(accessories, courseBaseRepo, ctx);
            await courseBaseRepo.SaveChange();
        }
    }
}

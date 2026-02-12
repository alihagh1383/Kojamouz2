using Kojamouz.Domain._Base;
using Kojamouz.Domain.CourseBase;
using Kojamouz.Domain.CourseBase.ValueObjects;
using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.CourseBase.Command
{
    public record CommandInstituteCourseBaseAddImage
        (string UserId, string InstituteId, string CouseBaseId, Stream Reader)
        : IRequest;
    public class CommandInstituteCourseBaseAddImageHandler
        (IInstituteRepo instituteRepo, ICourseBaseRepo courseBaseRepo, UserHasRole userHasRole, IFileRepo fileRepo)
        : IRequestHandler<CommandInstituteCourseBaseAddImage>
    {
        public async Task Request(CommandInstituteCourseBaseAddImage request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            InstituteId instituteId = InstituteId.TryCreate(request.InstituteId);
            CourseBaseId courseBaseId = CourseBaseId.TryCreate(request.CouseBaseId);

            InstituteModel institute = await instituteRepo.GetInstitute(instituteId, ctx) ?? throw new InstituteNotExist();
            if (!userHasRole.AddCourseBase(userId, institute)) throw new UserNotInRole();
            CourseBaseModel courseBase = await courseBaseRepo.GetAsync(courseBaseId, ctx) ?? throw new CourseBaseNotExist();

            string imageName = await fileRepo.UplaodImage(request.Reader);
            courseBase.Images.AddImage(imageName);
            await courseBase.UpdateImages(courseBase.Images, courseBaseRepo, ctx);
            await courseBaseRepo.SaveChange();
        }
    }
}

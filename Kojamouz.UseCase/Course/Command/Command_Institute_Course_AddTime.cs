using Kojamouz.Domain.Course;
using Kojamouz.Domain.Course.ValueObjects;
using Kojamouz.Domain.CourseBase;
using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.Course.Command
{
    public record CommandInstituteCourseAddTime
         (string UserId, string InstituteId, string CourseId, string Day, string Time, string Len)
         : IRequest;
    public class CommandInstituteCourseAddTimeHandler
      (IInstituteRepo instituteRepo, UserHasRole userHasRole, ICourseBaseRepo courseBaseRepo, ICourseRepo courseRepo)
        : IRequestHandler<CommandInstituteCourseAddTime>
    {
        public async Task Request(CommandInstituteCourseAddTime request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            InstituteId instituteId = InstituteId.TryCreate(request.InstituteId);
            CourseId courseId = CourseId.TryCreate(request.CourseId);
            CourseTime time = CourseTime.TryCreate(Enum.Parse<Days>(request.Day), request.Time, request.Len);

            InstituteModel institute = await instituteRepo.GetInstitute(instituteId, ctx) ?? throw new InstituteNotExist();
            if (!userHasRole.AddCourse(userId, institute)) throw new UserNotInRole();
            CourseModel course = await courseRepo.Get(courseId, ctx) ?? throw new CourseNotExist();
            await course.AddTime(time, courseRepo, ctx);
            await courseRepo.SaveChange();
        }
    }
}

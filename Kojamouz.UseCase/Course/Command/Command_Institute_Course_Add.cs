using Kojamouz.Domain.Course;
using Kojamouz.Domain.Course.ValueObjects;
using Kojamouz.Domain.CourseBase;
using Kojamouz.Domain.CourseBase.ValueObjects;
using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.Domain.Location;
using Kojamouz.Domain.Location.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.Course.Command
{
    public record CommandInstituteCourseAdd
        (string UserId, string InstituteId, string CourseBaseId, string LocationId, string Name, double Price, string TeacherPhone)
        : IRequest;
    public class CommandInstituteCourseAddHandler
        (IInstituteRepo instituteRepo, UserHasRole userHasRole, ICourseBaseRepo courseBaseRepo, ICourseRepo courseRepo, ILocationRepo locationRepo)
        : IRequestHandler<CommandInstituteCourseAdd>
    {
        public async Task Request(CommandInstituteCourseAdd request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);

            if (!await userHasRole.UserIsTeacher(request.TeacherPhone, ctx))
                throw new UserIsNotTeacher();

                if (!await userHasRole.ValidUser(userId, ctx))
                    throw new UserNotValid();

            UserHasRole.User Teacher = await userHasRole.GetUser(request.TeacherPhone,ctx);
            InstituteId instituteId = InstituteId.TryCreate(request.InstituteId);
            CourseBaseId courseBaseId = CourseBaseId.TryCreate(request.CourseBaseId);
            CourseName name = CourseName.TryCreate(request.Name);
            CoursePrice price = CoursePrice.TryCreate(request.Price);
            LocationId locationId = LocationId.TryCreate(request.LocationId);

            InstituteModel institute = await instituteRepo.GetInstitute(instituteId, ctx) ?? throw new InstituteNotExist();
            if (!userHasRole.AddCourse(userId, institute)) throw new UserNotInRole();
            if (!await courseBaseRepo.ExistAsync(courseBaseId, ctx)) throw new CourseBaseNotExist();
            if (!await locationRepo.ExistAsync(locationId, ctx)) throw new LocationNotExist();
            CourseModel course = CourseModel.Create(CourseId.Create(), courseBaseId, name, instituteId, price, locationId, Guid.Parse(Teacher.Id));
            await courseRepo.AddAsync(course, ctx);
            await courseRepo.SaveChange();
        }
    }
}

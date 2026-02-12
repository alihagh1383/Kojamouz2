using Kojamouz.Domain.CourseBase;
using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.CourseBase.Query
{
    public record QueryInstituteCourseBaseGetMy
        (string UserId, string InstituteId)
        : IRequest<QueryInstituteCourseBaseGetMyDto>;
    public record QueryInstituteCourseBaseGetMyDto(
        ICollection<QueryInstituteCourseBaseGetMyDtoItem> Courses);
    public record QueryInstituteCourseBaseGetMyDtoItem(string Id, string Name, bool IsVerify);
    public class QueryInstituteCourseBaseGetMyHandler
        (IInstituteRepo instituteRepo, UserHasRole userHasRole, ICourseBaseRepo courseBaseRepo)
        : IRequestHandler<QueryInstituteCourseBaseGetMy, QueryInstituteCourseBaseGetMyDto>
    {
        public async Task<QueryInstituteCourseBaseGetMyDto> Request(QueryInstituteCourseBaseGetMy request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            InstituteId instituteId = InstituteId.TryCreate(request.InstituteId);

            InstituteModel institute = await instituteRepo.GetInstitute(instituteId, ctx) ?? throw new InstituteNotExist();

            if (!userHasRole.GetCourseBase(userId, institute))
                throw new UserNotInRole();

            CourseBaseModel[] courseBases = await courseBaseRepo.GetInstituteAsync(instituteId, ctx);
            return new QueryInstituteCourseBaseGetMyDto(
                [.. courseBases.Select(c =>
                new QueryInstituteCourseBaseGetMyDtoItem(
                    c.Id.ToString(),
                    c.Name.Value,
                    c.Verify.Value))]);
        }
    }
}

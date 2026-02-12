using Kojamouz.Domain.Course;
using Kojamouz.Domain.Course.ValueObjects;
using Kojamouz.Domain.CourseBase;
using Kojamouz.Domain.CourseBase.ValueObjects;
using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;
using Kojamouz.UseCase.Course.Query;

namespace Kojamouz.UseCase.CourseBase.Query
{
    public record QueryInstituteCourseBaseGetOne
        (string UserId, string InstituteId, string CourseBaseId) : IRequest<QueryInstituteCourseBaseGetOneDto>;
    public record QueryInstituteCourseBaseGetOneDto(
        string Id,
        string Institute,
        string Name,
        string[] Images,
        Dictionary<string, int> BuyableItems,
        string[] Accessories,
        bool IsVerify,
        ICollection<QueryInstituteCourseBaseGetOneDTOItem> course);
    public record QueryInstituteCourseBaseGetOneDTOItem
       (
       string CourseId,
       string CourseName,
       ICollection<string> Times,
       ICollection<string> Files,
       string Price
       );
    public class QueryInstituteCourseBaseGetOneHandler
        (IInstituteRepo instituteRepo, UserHasRole userHasRole, ICourseBaseRepo courseBaseRepo, ICourseRepo courseRepo)
        : IRequestHandler<QueryInstituteCourseBaseGetOne, QueryInstituteCourseBaseGetOneDto>
    {
        public async Task<QueryInstituteCourseBaseGetOneDto> Request(QueryInstituteCourseBaseGetOne request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            InstituteId instituteId = InstituteId.TryCreate(request.InstituteId);
            CourseBaseId courseBaseId = CourseBaseId.TryCreate(request.CourseBaseId);

            InstituteModel institute = await instituteRepo.GetInstitute(instituteId, ctx) ?? throw new InstituteNotExist();

            if (!userHasRole.GetCourseBase(userId, institute))
                throw new UserNotInRole();

            CourseBaseModel courseBase = await courseBaseRepo.GetAsync(courseBaseId, ctx) ?? throw new CourseBaseNotExist();

            return new QueryInstituteCourseBaseGetOneDto(
                courseBase.Id.Value.ToString(),
                courseBase.InsId.Value.ToString(),
                courseBase.Name.Value.ToString(),
                [.. courseBase.Images.Image],
                courseBase.ByableItems.Names.Index().Select(p => new KeyValuePair<string, int>(p.Item, courseBase.ByableItems.Prices.ElementAt(p.Index))).ToDictionary(),
                [.. courseBase.Accessories.Value],
                courseBase.Verify.Value,
                [..courseRepo.GetCourseForCourseBase(courseBase.Id.Value,ctx).Result.Select
                    ( c =>

                          new QueryInstituteCourseBaseGetOneDTOItem
                             (
                              c.id.ToString(),
                              c.Name.Value,
                              c.Times.Select(t => $"{t.Day} , {t.Len} , {t.Time} ").ToList(),
                              c.Files.Images.ToList(),
                              c.Price.ToString()!
                              )

                    )]
                );
        }
    }
}

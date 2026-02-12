using Kojamouz.Domain.Course;
using Kojamouz.Domain.CourseBase;
using Kojamouz.Domain.Location;
using Kojamouz.UseCase._Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.UseCase.Course.Query
{
    public record QueryCourseGetListInstitute
    (
        string CourseBaseId
    ) : IRequest<QueryCourseGetListInstituteDTO>;

    public class QueryCourseGetListInstituteHandler(ICourseRepo courseRepo, UserHasRole userHasRole, ILocationRepo locationRepo) : IRequestHandler<QueryCourseGetListInstitute, QueryCourseGetListInstituteDTO>
    {
        public async Task<QueryCourseGetListInstituteDTO> Request(QueryCourseGetListInstitute request, CancellationToken ctx = default)
        {
            Guid courseBaseId = Guid.Parse(request.CourseBaseId);
            CourseModel[] course = await courseRepo.GetCourseForCourseBase(courseBaseId, ctx);

            return new QueryCourseGetListInstituteDTO
                ([..
                course.Select
                (  c =>

                      new QueryCourseGetListInstituteDTOItem
                         (
                          c.id.ToString(),
                          c.Name.Value,
                          c.Times.Select(t => $"{t.Day} , {t.Len} , {t.Time} ").ToList(),
                          c.Files.Images.ToList(),
                          c.Price.ToString()!,
                          User.Create( userHasRole.GetUser(c.TeacherId).Result),
                          locationRepo.GetAsync(c.LocationId,ctx).Result!.Name.Value
                          )

                )]
                );
        }
    }

    public record QueryCourseGetListInstituteDTO
        (
        ICollection<QueryCourseGetListInstituteDTOItem> course
        );
    public record QueryCourseGetListInstituteDTOItem
        (
        string CourseId,
        string CourseName,
        ICollection<string> Times,
        ICollection<string> Files,
        string Price,
        User Teacher,
        string Location
        );
    public record User(string Name, string Username, string Phone, string Family)
    {
        public static User Create(UserHasRole.User user)
        {
            return new User(user.Name, user.Username, user.Phone, user.Family);
        }
    };


}

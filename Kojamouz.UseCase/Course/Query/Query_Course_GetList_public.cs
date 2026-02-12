using Kojamouz.Domain.Course;
using Kojamouz.Domain.CourseBase;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.UseCase.Course.Query
{
    public record QueryCourseGetListPublic
    (
        string CourseBaseId
    ) : IRequest<QueryCourseGetListPublicDTO>;

    public class QueryCourseGetListPublicHandler(ICourseRepo courseRepo) : IRequestHandler<QueryCourseGetListPublic, QueryCourseGetListPublicDTO>
    {
        public async Task<QueryCourseGetListPublicDTO> Request(QueryCourseGetListPublic request, CancellationToken ctx = default)
        {
            Guid courseBaseId = Guid.Parse(request.CourseBaseId);
            CourseModel[] course = await courseRepo.GetCourseForCourseBase(courseBaseId, ctx);

            return new QueryCourseGetListPublicDTO
                ([..
                course.Select
                ( c =>

                      new QueryCourseGetListPublicDTOItem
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

    public record QueryCourseGetListPublicDTO
        (
        ICollection<QueryCourseGetListPublicDTOItem> course
        );
    public record QueryCourseGetListPublicDTOItem
        (
        string CourseId,
        string CourseName,
        ICollection<string> Times,
        ICollection<string> Files,
        string Price
        );


}

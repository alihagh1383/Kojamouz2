using Kojamouz.Domain.Institute;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase._Admin.Institute.Query
{
    public record QueryAdminInstituteGetWaiteForSubmit
        (string UserId, int Page = 0, int Count = -1)
        : IRequest<QueryAdminInstituteGetWaiteForSubmitDto>;
    public record QueryAdminInstituteGetWaiteForSubmitDto
        (ICollection<QueryAdminInstituteGetWaiteForSubmitDtoItem> Institutes);
    public record QueryAdminInstituteGetWaiteForSubmitDtoItem
        (string Name, string Id);

    public class QueryAdminInstituteGetWaiteForSubmitHandler
        (UserHasRole userHasRole, IInstituteRepo instituteRepo)
        : IRequestHandler<QueryAdminInstituteGetWaiteForSubmit, QueryAdminInstituteGetWaiteForSubmitDto>
    {
        public async Task<QueryAdminInstituteGetWaiteForSubmitDto> Request(QueryAdminInstituteGetWaiteForSubmit request, CancellationToken ctx = default)
        {
            if (request.Page < 0)
                throw new PageNumberNotValid();
            var userId = Guid.Parse(request.UserId);
            if (! await userHasRole.VerifyInstitute(userId, ctx)) throw new UserNotInRole();
            var institutes = await instituteRepo.GetInstitutesWaiteForSubmits(request.Page, request.Count, ctx);
            return new QueryAdminInstituteGetWaiteForSubmitDto(
                [.. institutes.Select(p => new QueryAdminInstituteGetWaiteForSubmitDtoItem(p.Name.Value, p.Id.ToString()))]);

        }
    }
}

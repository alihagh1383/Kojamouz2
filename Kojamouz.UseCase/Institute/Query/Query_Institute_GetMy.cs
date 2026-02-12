using Kojamouz.Domain.Institute;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.Institute.Query;

public record QueryInstituteGetListOfMy(
    string UserId
) : IRequest<QueryInstituteGetListOfMyDto>;

public class QueryInstituteGetListOfMyHandler
(UserHasRole userHasRole, IInstituteRepo instituteRepo)
: IRequestHandler<QueryInstituteGetListOfMy, QueryInstituteGetListOfMyDto>
{
    public async Task<QueryInstituteGetListOfMyDto> Request(QueryInstituteGetListOfMy request, CancellationToken ctx = default)
    {
        Guid userId = Guid.Parse(request.UserId);

        if (! await userHasRole.ValidUser(userId, ctx))
            throw new UserNotValid();

        InstituteModel[] institutes = await instituteRepo.GetUserInstitutes(userId, ctx);

        return new QueryInstituteGetListOfMyDto(
            [.. institutes.Select(i =>
                new QueryInstituteGetListOfMyDtoItem(
                    i.Name.Value.ToString(),
                    i.Id.Value.ToString(),
                    i.Role.GetRole(userId).ToString()
            ))]);
    }
}
public record QueryInstituteGetListOfMyDto(
    List<QueryInstituteGetListOfMyDtoItem> Institutes
);
public record QueryInstituteGetListOfMyDtoItem(
    string Name,
    string Id,
    string Role
);

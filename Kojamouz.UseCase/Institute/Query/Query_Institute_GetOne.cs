
using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.Institute.Query;

public record QueryInstituteGetOne(
    string UserId, string InstituteId
) : IRequest<QueryInstituteGetOneDto>;
public class QueryInstituteGetOneHandler
(UserHasRole userHasRole, IInstituteRepo instituteRepo)
: IRequestHandler<QueryInstituteGetOne, QueryInstituteGetOneDto>
{
    public async Task<QueryInstituteGetOneDto> Request(QueryInstituteGetOne request, CancellationToken ctx = default)
    {
        InstituteId instituteId = InstituteId.TryCreate(request.InstituteId);
        Guid userId = Guid.Parse(request.UserId);

        if (! await userHasRole.ValidUser(userId, ctx))
            throw new UserNotValid();

        InstituteModel institute = await instituteRepo.GetInstitute(instituteId, ctx) ?? throw new InstituteNotExist();

        if (!userHasRole.InstituteOwner(userId, institute))
            throw new UserNotInstituteOwner();

        return new QueryInstituteGetOneDto(
            institute.Name.Value,
            institute.Address?.ToString(),
            institute.ForVerify.AdminSubmit,
            [.. institute.Files.Image],
            institute.Files.Logo,
            institute.License?.LicenseCode,
            institute.License?.LicenseFile,
            institute.ForVerify.SubmitForVerify
        );
    }
}
public record class QueryInstituteGetOneDto(
    string Name,
    string? Address,
    bool IsVerify,
    List<string> Files,
    string? Logo,
    string? LisenseCode,
    string? LisenseFile,
    bool WhaitForVerify);
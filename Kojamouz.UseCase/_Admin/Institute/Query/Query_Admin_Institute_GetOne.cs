using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;
using Kojamouz.UseCase.Institute;

namespace Kojamouz.UseCase._Admin.Institute.Query;

public record QueryAdminInstituteGetOne(
    string UserId, string InstituteId
) : IRequest<QueryAdminInstituteGetOneDto>;

public class QueryAdminInstituteGetOneHandler
(UserHasRole userHasRole, IInstituteRepo instituteRepo)
: IRequestHandler<QueryAdminInstituteGetOne, QueryAdminInstituteGetOneDto>
{
    public async Task<QueryAdminInstituteGetOneDto> Request(QueryAdminInstituteGetOne request, CancellationToken ctx = default)
    {
        InstituteId instituteId = InstituteId.TryCreate(request.InstituteId);
        Guid userId = Guid.Parse(request.UserId);

        if (!await userHasRole.VerifyInstitute(userId, ctx))
            throw new UserNotInRole();

        InstituteModel institute = await instituteRepo.GetInstitute(instituteId, ctx) ?? throw new InstituteNotExist();
        UserHasRole.User owner = await userHasRole.GetUser(institute.Owner) ?? throw new InstituteOwnerNotValid();

        return new QueryAdminInstituteGetOneDto(
            new QueryAdminInstituteGetOneDtoUser(
                owner.Name,
                owner.Birthday,
                owner.Phone,
                owner.NationalCode,
                owner.Gender
            ),
            new QueryAdminInstituteGetOneDtoInstitute(
                institute.Id.Value.ToString(),
                institute.Address?.ToString(),
                [.. institute.Files.Image],
                institute.Files.Logo,
                institute.License?.LicenseCode,
                institute.License?.LicenseFile
            ));
    }
}

public record QueryAdminInstituteGetOneDto(
    QueryAdminInstituteGetOneDtoUser User,
    QueryAdminInstituteGetOneDtoInstitute Institute
);
public record QueryAdminInstituteGetOneDtoUser(
    string Name,
    string Birthday,
    string Phone,
    string NationalCode,
    string Gender
);
public record QueryAdminInstituteGetOneDtoInstitute(
    string Name,
    string? Address,
    List<string> Files,
    string? Logo,
    string? LisenseCode,
    string? LisenseFile
);

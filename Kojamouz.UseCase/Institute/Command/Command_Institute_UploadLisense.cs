using Kojamouz.Domain._Base;
using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.Institute.Command;

public record CommandInstituteUploadLisense(
    string InstituteId,
    string UserId,
    Stream File
) : IRequest;

public class CommandInstituteUploadLisenseHandler(
    UserHasRole userHasRole,
    IInstituteRepo instituteRepo,
    IFileRepo fileRepo)
    : IRequestHandler<CommandInstituteUploadLisense>
{
    public async Task Request(CommandInstituteUploadLisense request, CancellationToken ctx = default)
    {
        InstituteId insId = InstituteId.TryCreate(request.InstituteId);
        Guid userId = Guid.Parse(request.UserId);

        if (!await userHasRole.ValidUser(userId, ctx))
            throw new UserNotValid();

        InstituteModel institute = await instituteRepo.GetInstitute(insId, ctx) ?? throw new InstituteNotExist();

        if (!userHasRole.InstituteOwner(userId, institute))
            throw new UserNotInstituteOwner();

        string fileName = await fileRepo.UplaodImage(request.File);

        await institute.SetLicenseFile(fileName, instituteRepo, ctx);
        await instituteRepo.SaveChange();
    }
}
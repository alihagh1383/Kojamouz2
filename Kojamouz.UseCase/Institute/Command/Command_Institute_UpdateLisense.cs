using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.Institute.Command;

public record CommandInstituteUpdateLisense(
    string InstituteId, string UserId, string LisenseId
) : IRequest;

public class CommandInstituteUpdateLisenseHandler
(UserHasRole userHasRole, IInstituteRepo instituteRepo)
: IRequestHandler<CommandInstituteUpdateLisense>
{
    public async Task Request(CommandInstituteUpdateLisense request, CancellationToken ctx = default)
    {
        InstituteId instituteId = InstituteId.TryCreate(request.InstituteId);
        Guid userId = Guid.Parse(request.UserId);

        if (!await userHasRole.ValidUser(userId, ctx))
            throw new UserNotValid();

        InstituteModel institute = await instituteRepo.GetInstitute(instituteId, ctx) ?? throw new InstituteNotExist();

        if (!userHasRole.InstituteOwner(userId, institute))
            throw new UserNotInstituteOwner();

        await institute.SetLicenseCode(request.LisenseId, instituteRepo, ctx);
        await instituteRepo.SaveChange();
    }
}

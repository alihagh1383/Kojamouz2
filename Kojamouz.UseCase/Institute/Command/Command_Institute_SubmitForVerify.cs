
using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.Institute.Command;

public record CommandInstituteSubmitForVerify(
    string InstituteId, string UserId
) : IRequest;

public class CommandInstituteSubmitForVerifyHandler
(UserHasRole userHasRole, IInstituteRepo instituteRepo)
: IRequestHandler<CommandInstituteSubmitForVerify>
{
    public async Task Request(CommandInstituteSubmitForVerify request, CancellationToken ctx = default)
    {
        InstituteId instituteId = InstituteId.TryCreate(request.InstituteId);
        Guid userId = Guid.Parse(request.UserId);

        if (! await userHasRole.ValidUser(userId, ctx))
            throw new UserNotValid();

        InstituteModel institute = await instituteRepo.GetInstitute(instituteId, ctx) ?? throw new InstituteNotExist();

        if (!userHasRole.InstituteOwner(userId, institute))
            throw new UserNotInstituteOwner();

        await institute.SubmitForVerify(instituteRepo, ctx);
        await instituteRepo.SaveChange();
    }
}

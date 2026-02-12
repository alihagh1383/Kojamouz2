using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase._Admin.Institute.Command;

public record CommandAdminInstituteVerify(
    string UserId,
    string InstituteId
) : IRequest;

public class CommandAdminInstituteVerifyHandler(UserHasRole userHasRole, IInstituteRepo instituteRepo)
    : IRequestHandler<CommandAdminInstituteVerify>
{
    public async Task Request(CommandAdminInstituteVerify request, CancellationToken ctx = default)
    {
        Guid userId = Guid.Parse(request.UserId);

        if (! await userHasRole.VerifyInstitute(userId, ctx))
            throw new UserNotInRole();

        InstituteId instituteId = InstituteId.TryCreate(request.InstituteId);

        InstituteModel? institute = await instituteRepo.GetInstitute(instituteId, ctx);
        if (institute is null) throw new InstituteNotExist();
        await institute.Verify(userId, instituteRepo, ctx);
        await instituteRepo.SaveChange();
    }
}
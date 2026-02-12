using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.Institute.Command;

public record CommandInstituteAdd(
    string Name, string UserId
) : IRequest;

public class CommandInstituteAddHandler
(UserHasRole userHasRole, IInstituteRepo instituteRepo)
: IRequestHandler<CommandInstituteAdd>
{
    public async Task Request(CommandInstituteAdd request, CancellationToken ctx = default)
    {
        InstituteName name = InstituteName.TryCreate(request.Name);
        Guid userId = Guid.Parse(request.UserId);

        if (! await userHasRole.ValidUser(userId, ctx))
            throw new UserNotValid();

        InstituteModel institute = InstituteModel.Create(
            InstituteId.Create(),
            name,
            userId
        );

        await instituteRepo.AddAsync(institute, ctx);
        await instituteRepo.SaveChange();
    }
}


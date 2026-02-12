using Kojamouz.Domain.Institute;
using Kojamouz.UseCase._Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.UseCase.Teacher.Command
{
    public record CommandInstituteTeacherAdd
    (
        string UserId,
        string InstituteId,
        string Phone,
        string Password
    ) : IRequest;

    public class CommandInstituteTeacherAddHandler
        (IInstituteRepo instituteRepo, UserHasRole userHasRole) : IRequestHandler<CommandInstituteTeacherAdd>
    {
        public async Task Request(CommandInstituteTeacherAdd request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            Guid instituteId = Guid.Parse(request.InstituteId);
            InstituteModel? institute = await instituteRepo.GetInstitutesForID(instituteId, ctx) ?? throw new InstituteNotExist();

            if (!userHasRole.InstituteOwner(userId, institute))
                throw new UserNotInRole();

            if(! await userHasRole.ExistUser(request.Phone,ctx))
            {
                await userHasRole.AddUser(request.Phone,request.Password,ctx);
            }

           await userHasRole.AddTecherRole(request.Phone,ctx);

        }
    }
}

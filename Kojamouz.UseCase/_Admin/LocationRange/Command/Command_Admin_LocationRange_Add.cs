using Kojamouz.Domain.Location;
using Kojamouz.Domain.Location.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase._Admin.LocationRange.Command;

public record CommandAdminLocationRangeAdd(
    string UserId,
    string Name,
    string? Parent,
    double x,
    double y
) : IRequest;

public class CommandAdminLocationRangeAddHandler(UserHasRole userHasRole, ILocationRepo locationRepo)
    : IRequestHandler<CommandAdminLocationRangeAdd>
{
    public async Task Request(CommandAdminLocationRangeAdd request, CancellationToken ctx = default)
    {
        Guid userId = Guid.Parse(request.UserId);
        LocationName name = LocationName.TryCreate(request.Name);
        LocationPoint point = LocationPoint.TryCreate(request.x, request.y);

        if (!await userHasRole.AddLocationRange(userId, ctx))
            throw new UserNotInRole();

        LocationModel location = LocationModel.Create(name, LocationId.Create(), point, userId);
        switch (request.Parent)
        {
            case null:
                {
                    await locationRepo.AddAsync(location, ctx);
                    break;
                }
            case not null:
                {
                    LocationId parentId = LocationId.TryCreate(request.Parent);
                    LocationModel parent = await locationRepo.GetAsync(parentId, ctx) ?? throw new LocationPatentNotExist();
                    await parent.AddSubLocation(location, locationRepo, ctx);
                    break;
                }
        }

        await locationRepo.SaveChange();
    }
}
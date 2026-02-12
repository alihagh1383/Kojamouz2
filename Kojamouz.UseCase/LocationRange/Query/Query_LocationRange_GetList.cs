using Kojamouz.Domain.Location;

namespace Kojamouz.UseCase.LocationRange.Query;

public record QueryLocationRangeGetList(
    int Page = 0,
    int Count = -1
) : IRequest<QueryLocationRangeGetListDto>;

public class QueryLocationRangeGetListHandler(ILocationRepo locationRepo)
    : IRequestHandler<QueryLocationRangeGetList, QueryLocationRangeGetListDto>
{
    public async Task<QueryLocationRangeGetListDto> Request(QueryLocationRangeGetList request,
        CancellationToken ctx = default)
    {
        if (request.Page < 0)
            throw new PageNumberNotValid();

        var locs = (await locationRepo.GetAllAsync(request.Page, request.Count, ctx));
        var dict = locs.ToDictionary(c => c.Id.Value, c =>
          new QueryLocationRangeGetListDtoItem(c.Id.Value, c.Name.ToString()!, (c.Point.X, c.Point.Y), []));

        // اتصال فرزندها
        foreach (var dto in locs)
        {
            var parent = dict[dto.Id.Value];
            foreach (var childId in dto.SubLocations)
            {
                if (dict.TryGetValue(childId.Value, out QueryLocationRangeGetListDtoItem? value))
                {
                    parent.Subs.Add(value);
                }
            }
        }

        // پیدا کردن ریشه‌ها (کسانی که در لیست بچه‌ی هیچ‌کسی نیستند)
        var allChildIds = locs.SelectMany(c => c.SubLocations.Select(P => P.Value)).ToHashSet();
        return new QueryLocationRangeGetListDto([.. dict.Values.Where(c => !allChildIds.Contains(c.Id))]);


    }
}

public record QueryLocationRangeGetListDto(
    ICollection<QueryLocationRangeGetListDtoItem> Locations
);

public record QueryLocationRangeGetListDtoItem(
    Guid Id,
    string Name,
    (double x, double y) Point,
    ICollection<QueryLocationRangeGetListDtoItem> Subs
);
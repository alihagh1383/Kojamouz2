using Kojamouz.Domain.Category;
using Kojamouz.UseCase.LocationRange.Query;
using System.Threading;

namespace Kojamouz.UseCase.Category.Query;

public record QueryCategoryGetList(
    int Page = 0,
    int Count = -1
) : IRequest<QueryCategoryGetListDTO>;

public class QueryCategoryGetListHandler(ICategoryRepo categoryRepo)
    : IRequestHandler<QueryCategoryGetList, QueryCategoryGetListDTO>
{
    public async Task<QueryCategoryGetListDTO> Request(QueryCategoryGetList request, CancellationToken ctx = default)
    {
        if (request.Page < 0)
            throw new PageNumberNotValid();

        var locs = (await categoryRepo.GetAllAsync(request.Page, request.Count, ctx));
        var dict = locs.ToDictionary(c => c.Id.Value, c =>
     new QueryCategoryGetListDTOItem(c.Id.Value, c.Name.ToString()!, c.Image.ToString(), []));

        // اتصال فرزندها
        foreach (var dto in locs)
        {
            var parent = dict[dto.Id.Value];
            foreach (var childId in dto.SubCategories)
            {
                if (dict.TryGetValue(childId.Value, out QueryCategoryGetListDTOItem? value))
                {
                    parent.Categories.Add(value);
                }
            }
        }

        // پیدا کردن ریشه‌ها (کسانی که در لیست بچه‌ی هیچ‌کسی نیستند)
        var allChildIds = locs.SelectMany(c => c.SubCategories.Select(P => P.Value)).ToHashSet();
        return new QueryCategoryGetListDTO([.. dict.Values.Where(c => !allChildIds.Contains(c.Id))]);

    }
}

public record QueryCategoryGetListDTO(
    ICollection<QueryCategoryGetListDTOItem> Categories
);

public record QueryCategoryGetListDTOItem(
    Guid Id,
    string Name,
    string Image,
    ICollection<QueryCategoryGetListDTOItem> Categories
);
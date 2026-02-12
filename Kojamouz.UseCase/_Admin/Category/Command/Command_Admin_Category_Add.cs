using Kojamouz.Domain._Base;
using Kojamouz.Domain.Category;
using Kojamouz.Domain.Category.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase._Admin.Category.Command;

public record CommandAdminCategoryAdd(
    string UserId,
    string Name,
    Stream? Image,
    string? ParentId
) : IRequest;

public class CommandAdminCategoryAddHandler(UserHasRole userHasRole, ICategoryRepo categoryRepo, IFileRepo fileRepo)
    : IRequestHandler<CommandAdminCategoryAdd>
{
    public async Task Request(CommandAdminCategoryAdd request, CancellationToken ctx = default)
    {
        Guid userId = Guid.Parse(request.UserId);
        CategoryName categoryName = CategoryName.TryCreate(request.Name);

        if (!await userHasRole.AddCategory(userId, ctx))
            throw new UserNotValid();

        var image = request.Image is null ? CategoryImage.CreateEmpty() : CategoryImage.TryCreate(await fileRepo.UplaodImage(request.Image));

        CategoryModel newCategory = CategoryModel.Create(categoryName, CategoryId.Create(), image, userId);

        switch (request.ParentId)
        {
            case null:
                {
                    await categoryRepo.AddAsync(newCategory, ctx);
                    break;
                }
            case not null:
                {
                    CategoryId parentCategoryId = CategoryId.TryCreate(request.ParentId);
                    CategoryModel parentCategory = await categoryRepo.GetAsync(parentCategoryId, ctx) ??
                                         throw new CategoryPatentNotExist();
                    await parentCategory.AddSubCategory(newCategory, categoryRepo, ctx);
                    break;
                }
        }
        await categoryRepo.SaveChange();
    }
}
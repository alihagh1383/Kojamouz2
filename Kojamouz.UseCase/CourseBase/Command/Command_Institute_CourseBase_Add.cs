using Kojamouz.Domain.Category;
using Kojamouz.Domain.Category.ValueObjects;
using Kojamouz.Domain.CourseBase;
using Kojamouz.Domain.CourseBase.ValueObjects;
using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.CourseBase.Command
{
    public record CommandInstituteCourseBaseAdd(
        string UserId,
        string InstituteId,
        string Name,
        string CategoryId,
        Dictionary<string, int> Items,
        string[] Accessories)
        : IRequest;
    public class CommandInstituteCourseBaseAddHandler
        (UserHasRole userHasRole, IInstituteRepo instituteRepo, ICourseBaseRepo courseBaseRepo, ICategoryRepo categoryRepo)
        : IRequestHandler<CommandInstituteCourseBaseAdd>
    {
        public async Task Request(CommandInstituteCourseBaseAdd request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            InstituteId instituteId = InstituteId.TryCreate(request.InstituteId);
            CategoryId categoryId = CategoryId.TryCreate(request.CategoryId);
            CourseBaseName name = CourseBaseName.TryCreate(request.Name);

            InstituteModel institute = await instituteRepo.GetInstitute(instituteId, ctx) ?? throw new InstituteNotExist();
            CategoryModel category = await categoryRepo.GetAsync(categoryId, ctx) ?? throw new CategoryNotExist();

            if (!userHasRole.AddCourseBase(userId, institute))
                throw new UserNotInRole();

            CourseBaseModel courseBase = CourseBaseModel.Create(CourseBaseId.Create(), name, instituteId, categoryId);

            await courseBaseRepo.AddAsync(courseBase, ctx);
            await courseBaseRepo.SaveChange();

            CourseBaseBuyableItems items = new();
            foreach (KeyValuePair<string, int> item in request.Items.ToArray()) items.AddItems(item.Key, item.Value);
            await courseBase.UpdateBuyableItems(items, courseBaseRepo, ctx);
            await courseBaseRepo.SaveChange();

            CourseBaseAccessories accessories = new();
            foreach (string accessor in request.Accessories) accessories.AddAccessory(accessor);
            await courseBase.UpdateAccessories(accessories, courseBaseRepo, ctx);
            await courseBaseRepo.SaveChange();
        }
    }
}

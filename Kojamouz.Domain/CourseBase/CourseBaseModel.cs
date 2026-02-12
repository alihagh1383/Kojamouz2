using Kojamouz.Domain.Category.ValueObjects;
using Kojamouz.Domain.CourseBase.ValueObjects;
using Kojamouz.Domain.Institute.ValueObjects;

namespace Kojamouz.Domain.CourseBase
{
    public class CourseBaseModel
    {
        private CourseBaseModel() { }
        private CourseBaseModel(
        CourseBaseId id,
        CourseBaseName name,
        InstituteId insId,
        CategoryId categoryId)
        {
            Id = id;
            Name = name;
            InsId = insId;
            CategoryId = categoryId;
        }

        public CourseBaseId Id { get; private set; }
        public CourseBaseName Name { get; private set; }
        public CourseBaseBuyableItems ByableItems { get; private set; } = new();
        public CourseBaseAccessories Accessories { get; private set; } = new();
        public CourseBaseImages Images { get; private set; } = new();
        public InstituteId InsId { get; private set; }
        public CategoryId CategoryId { get; private set; }
        public CourseBaseAdminVerify Verify { get; private set; } = CourseBaseAdminVerify.TryCreate(false, Guid.Empty);
        public Guid id
        {
            get => Id.Value;
            private set { Id = CourseBaseId.TryCreate(value); }
        }
        public static CourseBaseModel Create(
            CourseBaseId id,
            CourseBaseName name,
            InstituteId insId,
            CategoryId categoryId)
        {
            //Todo
            return new CourseBaseModel(id, name, insId, categoryId);
        }

        public async Task UpdateAccessories(CourseBaseAccessories accessories, ICourseBaseRepo repo, CancellationToken cancellationToken)
        {
            Accessories = accessories;
            await repo.Update(Id, Accessories, cancellationToken);
        }
        public async Task UpdateBuyableItems(CourseBaseBuyableItems items, ICourseBaseRepo repo, CancellationToken cancellationToken)
        {
            ByableItems = items;
            await repo.Update(Id, ByableItems, cancellationToken);
        }
        public async Task UpdateImages(CourseBaseImages images, ICourseBaseRepo repo, CancellationToken cancellationToken)
        {
            Images = images;
            await repo.Update(Id, Images, cancellationToken);
        }
        public async Task AdminVerify(Guid user, ICourseBaseRepo baseRepo, CancellationToken cancellationToken)
        {
            Verify = CourseBaseAdminVerify.TryCreate(true, user);
            await baseRepo.UpdateVerify(Id, Verify, cancellationToken);
        }
    }
}

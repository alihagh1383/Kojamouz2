using Kojamouz.Domain.CourseBase.ValueObjects;
using Kojamouz.Domain.Institute.ValueObjects;

namespace Kojamouz.Domain.CourseBase
{
    public interface ICourseBaseRepo
    {
        public Task AddAsync(CourseBaseModel course, CancellationToken cancellationToken);
        public Task<CourseBaseModel?> GetAsync(CourseBaseId id, CancellationToken cancellationToken);
        public Task<bool> ExistAsync(CourseBaseId id, CancellationToken cancellationToken);
        public Task<CourseBaseModel[]> GetInstituteAsync(InstituteId id, CancellationToken cancellationToken);
        protected internal Task UpdateVerify(CourseBaseId id, CourseBaseAdminVerify verify, CancellationToken cancellationToken);
        protected internal Task Update(CourseBaseId id, CourseBaseAccessories accessories, CancellationToken cancellationToken);
        protected internal Task Update(CourseBaseId id, CourseBaseBuyableItems items, CancellationToken cancellationToken);
        protected internal Task Update(CourseBaseId id, CourseBaseImages images, CancellationToken cancellationToken);
        public Task SaveChange();

    }
}

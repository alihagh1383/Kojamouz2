using Kojamouz.Domain.Course.ValueObjects;

namespace Kojamouz.Domain.Course
{
    public interface ICourseRepo
    {
        public Task AddAsync(CourseModel course, CancellationToken cancellationToken);
        public Task SaveChange();
        public Task<CoursePrice> GetPriceById(CourseId id, CancellationToken cancellation);
        public Task<bool> ExistAsync(CourseId id, CancellationToken cancellation);
        public Task<CourseModel?> Get(CourseId id, CancellationToken cancellation);
        public Task<CourseModel[]> GetCourseForCourseBase(Guid id, CancellationToken cancellation);
        protected internal Task Update(CourseId id, CourseModelFiles courseFiles, CancellationToken cancellation);
        protected internal Task Update(CourseId id, IReadOnlyCollection<CourseTime> courseTimes, CancellationToken cancellation);
    }
}

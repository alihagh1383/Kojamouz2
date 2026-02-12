using Kojamouz.Domain.Course;
using Kojamouz.Domain.Course.ValueObjects;
using MongoDB.Driver;
using System.Threading;

namespace Kojamouz.Infra
{
    public class CourseRepo(IMongoDatabase database) : ICourseRepo
    {
        readonly IMongoCollection<CourseModel> models = database.GetCollection<CourseModel>("Courses");

        public async Task AddAsync(CourseModel course, CancellationToken cancellationToken)
            => await models.InsertOneAsync(course, new(), cancellationToken);

        public async Task<bool> ExistAsync(CourseId id, CancellationToken cancellationToken)
            => await models.Find(c => c.Id == id).AnyAsync(cancellationToken);

        public async Task<CourseModel?> Get(CourseId id, CancellationToken cancellation)
            => await models.Find(c => c.Id == id).FirstOrDefaultAsync(cancellation);

        public async Task<CourseModel[]> GetCourseForCourseBase(Guid id, CancellationToken cancellation) =>
          [.. await models.Find(c => c.BaseId.Value == id).ToListAsync()];

        public async Task<CoursePrice> GetPriceById(CourseId id, CancellationToken cancellation)
            => await models.Find(Builders<CourseModel>.Filter.Eq(p => p.Id, id)).Project(c => c.Price).FirstOrDefaultAsync(cancellation);

        public Task SaveChange() => Task.CompletedTask;

        async Task ICourseRepo.Update(CourseId id, CourseModelFiles courseFiles, CancellationToken cancellation)
            => await models.UpdateOneAsync(c => c.Id == id, Builders<CourseModel>.Update.Set(c => c.Files, courseFiles), cancellationToken: cancellation);

        async Task ICourseRepo.Update(CourseId id, IReadOnlyCollection<CourseTime> courseTimes, CancellationToken cancellation)
            => await models.UpdateOneAsync(c => c.Id == id, Builders<CourseModel>.Update.Set(c => c.Times, courseTimes), cancellationToken: cancellation);
    }
}
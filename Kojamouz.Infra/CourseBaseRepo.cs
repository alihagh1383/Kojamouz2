using Kojamouz.Domain.CourseBase;
using Kojamouz.Domain.CourseBase.ValueObjects;
using Kojamouz.Domain.Institute.ValueObjects;
using MongoDB.Driver;

namespace Kojamouz.Infra
{
    public class CourseBaseRepo(IMongoDatabase database) : ICourseBaseRepo
    {
        readonly IMongoCollection<CourseBaseModel> models = database.GetCollection<CourseBaseModel>("CourseBases");

        public async Task AddAsync(CourseBaseModel course, CancellationToken cancellationToken)
            => await models.InsertOneAsync(course, new(), cancellationToken);


        public async Task<bool> ExistAsync(CourseBaseId id, CancellationToken cancellationToken)
            => await models.Find(p => p.Id == id).AnyAsync(cancellationToken);


        public async Task<CourseBaseModel?> GetAsync(CourseBaseId id, CancellationToken cancellationToken)
            => await models.Find(p => p.Id == id).FirstOrDefaultAsync(cancellationToken);


        public async Task<CourseBaseModel[]> GetInstituteAsync(InstituteId id, CancellationToken cancellationToken)
            => [.. (await models.Find(p => p.Id == id).ToListAsync(cancellationToken))];


        public Task SaveChange() => Task.CompletedTask;

        async Task ICourseBaseRepo.Update(CourseBaseId id, CourseBaseAccessories accessories, CancellationToken cancellationToken) =>
            await models.UpdateOneAsync(p => p.Id == id, Builders<CourseBaseModel>.Update.Set(p => p.Accessories, accessories), cancellationToken: cancellationToken);


        async Task ICourseBaseRepo.Update(CourseBaseId id, CourseBaseBuyableItems items, CancellationToken cancellationToken) =>
            await models.UpdateOneAsync(p => p.Id == id, Builders<CourseBaseModel>.Update.Set(p => p.ByableItems, items), cancellationToken: cancellationToken);


        async Task ICourseBaseRepo.Update(CourseBaseId id, CourseBaseImages images, CancellationToken cancellationToken) =>
            await models.UpdateOneAsync(p => p.Id == id, Builders<CourseBaseModel>.Update.Set(p => p.Images, images), cancellationToken: cancellationToken);


        async Task ICourseBaseRepo.UpdateVerify(CourseBaseId id, CourseBaseAdminVerify verify, CancellationToken cancellationToken)
            => await models.UpdateOneAsync(p => p.Id == id, Builders<CourseBaseModel>.Update.Set(p => p.Verify, verify), cancellationToken: cancellationToken);
    }
}
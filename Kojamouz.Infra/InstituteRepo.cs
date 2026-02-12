using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Institute.ValueObjects;
using MongoDB.Driver;

namespace Kojamouz.Infra
{
    public class InstituteRepo(IMongoDatabase database) : IInstituteRepo
    {
        IMongoCollection<InstituteModel> models = database.GetCollection<InstituteModel>("Institutes");


        public async Task AddAsync(InstituteModel model, CancellationToken ctx) =>
            await models.InsertOneAsync(model, new(), ctx);

        public async Task<bool> ExistAsync(InstituteId id, CancellationToken ctx) =>
            await models.Find(p => p.Id == id).AnyAsync(ctx);

        public async Task<InstituteModel?> GetInstitute(InstituteId id, CancellationToken ctx) =>
            await models.Find(p => p.Id == id).FirstOrDefaultAsync(ctx);

        public async Task<InstituteModel?> GetInstitutesForID(Guid id, CancellationToken ctx) =>
            await models.Find(i => i.Id.Value == id).FirstOrDefaultAsync(ctx);

        public async Task<InstituteModel[]> GetInstitutesWaiteForSubmits(int page, int count, CancellationToken ctx) =>
            [.. await models.Find(p => p.ForVerify.SubmitForVerify == true).Skip(page * count).Limit(count).ToListAsync(ctx)];

        public async Task<InstituteModel[]> GetUserInstitutes(Guid id, CancellationToken ctx) 
            { var ins = await models.FindAsync(p => p.Owner == id, cancellationToken: ctx);
            return [.. (ins).ToList(ctx)];
            }
        public Task SaveChange() => Task.CompletedTask;

        async Task IInstituteRepo.UpdateAddress(InstituteId id, InstituteAddress address, CancellationToken ctx) =>
            await models.UpdateOneAsync(p => p.Id == id, Builders<InstituteModel>.Update.Set(p => p.Address, address), cancellationToken: ctx);

        async Task IInstituteRepo.UpdateLicense(InstituteId id, InstituteLicense license, CancellationToken ctx) =>
            await models.UpdateOneAsync(p => p.Id == id, Builders<InstituteModel>.Update.Set(p => p.License, license), cancellationToken: ctx);

        async Task IInstituteRepo.UpdateVerify(InstituteId id, InstituteForVerify verify, CancellationToken ctx) =>
            await models.UpdateOneAsync(p => p.Id == id, Builders<InstituteModel>.Update.Set(p => p.ForVerify, verify), cancellationToken: ctx);
    }
}
using Kojamouz.Domain.Institute.ValueObjects;

namespace Kojamouz.Domain.Institute
{
    public interface IInstituteRepo
    {
        public Task AddAsync(InstituteModel model, CancellationToken ctx);
        public Task<bool> ExistAsync(InstituteId id, CancellationToken ctx);
        public Task<InstituteModel[]> GetUserInstitutes(Guid id, CancellationToken ctx);
        public Task<InstituteModel?> GetInstitutesForID(Guid id, CancellationToken ctx);
        public Task<InstituteModel[]> GetInstitutesWaiteForSubmits(int page, int count, CancellationToken ctx);
        public Task<InstituteModel?> GetInstitute(InstituteId id, CancellationToken ctx);
        protected internal Task UpdateAddress(InstituteId id, InstituteAddress address, CancellationToken ctx);
        protected internal Task UpdateLicense(InstituteId id, InstituteLicense license, CancellationToken ctx);
        protected internal Task UpdateVerify(InstituteId id, InstituteForVerify verify, CancellationToken ctx);
        public Task SaveChange();
    }
}

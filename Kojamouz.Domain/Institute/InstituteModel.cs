using Kojamouz.Domain.Institute.ValueObjects;

namespace Kojamouz.Domain.Institute
{
    public class InstituteModel
    {
        private InstituteModel() { }

        private InstituteModel(InstituteId id, InstituteName name, Guid owner)
        {
            Id = id;
            Name = name;
            Owner = owner;
        }

        public Guid id
        {
            get => Id.Value;
            private set { Id = InstituteId.TryCreate(value); }
        }

        public Guid Owner { get; private set; }
        public InstituteId Id { get; private set; }
        public InstituteName Name { get; private set; }
        public InstituteLicense License { get; private set; } = new InstituteLicense();
        public InstituteAddress Address { get; private set; } = InstituteAddress.CreateEmpty();
        public InstituteRole Role { get; init; } = new();
        public InstituteFiles Files { get; init; } = new();
        public InstituteForVerify ForVerify { get; init; } = new();

        public static InstituteModel Create(
            InstituteId id,
            InstituteName name,
            Guid owner)
        {
            if (owner == Guid.Empty) throw new InstituteOwnerIsEmpty();
            InstituteModel o = new(id, name, owner);
            o.Role.AddRole(owner, RoleType.Owner);
            return o;
        }

        public async Task UpdateAddress(string address, string postalCode, IInstituteRepo instituteRepo,
            CancellationToken cancellationToken)
        {
            if (Address.IsNull)
            {
                Address = new InstituteAddress(address, postalCode);
                return;
            }

            InstituteAddress a = Address;
            Address = new InstituteAddress(address, postalCode);
            await instituteRepo.UpdateAddress(Id, Address, cancellationToken);
        }

        public async Task SetLicenseFile(string file, IInstituteRepo instituteRepo, CancellationToken cancellationToken)
        {

            License = InstituteLicense.TryCreateFromFile(file, License);

            await instituteRepo.UpdateLicense(Id, License, cancellationToken);
        }

        public async Task SetLicenseCode(string code, IInstituteRepo instituteRepo, CancellationToken cancellationToken)
        {

            License = InstituteLicense.TryCreateFromCode(code, License);

            await instituteRepo.UpdateLicense(Id, License, cancellationToken);
        }

        public async Task Verify(Guid adminId, IInstituteRepo instituteRepo, CancellationToken cancellationToken)
        {
            if (Address.IsNull)
                throw new InstituteAddressIsEmpty();
            if (License.IsNull)
                throw new InstituteLicenseIsEmpty();
            Address.Verify();
            await instituteRepo.UpdateAddress(Id, Address, cancellationToken);
            License.Verify();
            await instituteRepo.UpdateLicense(Id, License, cancellationToken);
            ForVerify.SetAdminSubmit(adminId);
            await instituteRepo.UpdateVerify(Id, ForVerify, cancellationToken);
        }

        public async Task SubmitForVerify(IInstituteRepo instituteRepo, CancellationToken cancellationToken)
        {
            ForVerify.SetForSubmit();
            await instituteRepo.UpdateVerify(Id, ForVerify, cancellationToken);
        }
    }
}
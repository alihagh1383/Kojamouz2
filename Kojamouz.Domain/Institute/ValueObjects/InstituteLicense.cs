using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Institute.ValueObjects
{
    public class InstituteLicense : NullableValueObject<InstituteLicense>
    {
        public string? LicenseFile { get; private set; }
        public string? LicenseCode { get; private set; }
        public bool? IsVerify { get; private set; } = false;
        public new bool IsNull => string.IsNullOrWhiteSpace(LicenseFile) && string.IsNullOrWhiteSpace(LicenseCode);
        public InstituteLicense()
        {
        }

        public static InstituteLicense TryCreateFromFile(string file, InstituteLicense license)
        {
            if (string.IsNullOrWhiteSpace(file)) throw new InstituteLicenseFileIsEmpty();

            license.LicenseFile = file;
            return license;
        }

        public static InstituteLicense TryCreateFromCode(string code, InstituteLicense license)
        {
            if (string.IsNullOrWhiteSpace(code)) throw new InstituteLicenseCodeIsEmpty();

            license.LicenseCode = code;
            return license;
        }

        public void Verify()
        {
            IsVerify = true;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return LicenseFile;
            yield return LicenseCode;
            yield return IsVerify;
        }
    }
}
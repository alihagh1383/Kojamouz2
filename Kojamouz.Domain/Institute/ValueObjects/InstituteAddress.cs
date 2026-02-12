using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Institute.ValueObjects
{
    public class InstituteAddress : NullableValueObject<InstituteAddress>
    {
        public string Country { get; private set; } = string.Empty;
        public string Region { get; private set; } = string.Empty;
        public string City { get; private set; } = string.Empty;
        public string Address { get; private set; } = string.Empty;
        public string PostalCode { get; private set; } = string.Empty;
        public bool IsVerify { get; private set; } = false;
        private InstituteAddress() { }
        public InstituteAddress(string address, string postalCode)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new InstituteAddressAddressIsEmpty();
            if (string.IsNullOrWhiteSpace(postalCode))
                throw new InstituteAddressPostalCodeIsEmpty();
            string[] s = address.Split(',', 4, StringSplitOptions.RemoveEmptyEntries);
            if (s.Length < 4)
                throw new InstituteAddressAddressMostBe4PartByCommas();
            this.Country = s[0];
            this.Region = s[1];
            this.City = s[2];
            this.Address = s[3];
            if (postalCode.Any(c => !(c < '0' || c > '9')))
                throw new InstituteAddressPostalCodeMostBeNumber();
            this.PostalCode = postalCode;
            IsVerify = false;
        }
        private InstituteAddress(string country,
            string region,
            string city,
            string address,
            string postalCode,
            bool isVerify)
        {
            Country = country;
            Region = region;
            City = city;
            Address = address;
            PostalCode = postalCode;
            IsVerify = isVerify;
        }
        public static InstituteAddress TryCreate(string address, string postalCode)
        {

            if (string.IsNullOrWhiteSpace(address))
                throw new InstituteAddressAddressIsEmpty();
            if (string.IsNullOrWhiteSpace(postalCode))
                throw new InstituteAddressPostalCodeIsEmpty();
            string[] s = address.Split(',', 4, StringSplitOptions.RemoveEmptyEntries);
            if (s.Length < 4)
                throw new InstituteAddressAddressMostBe4PartByCommas();
            if (postalCode.Any(c => c is >= '0' and <= '9'))
                throw new InstituteAddressPostalCodeMostBeNumber();

            return new InstituteAddress(s[0], s[1], s[2], s[3], postalCode, false);
        }
        public void Verify() => IsVerify = true;
        public override bool Equals(object? obj) => obj is InstituteAddress url &&
            Country.Equals(url.Country) &&
            Region.Equals(url.Region) &&
            City.Equals(url.City) &&
            Address.Equals(url.Address) &&
            PostalCode.Equals(url.PostalCode) &&
            IsVerify.Equals(url.IsVerify);

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Country;
            yield return Region; ;
            yield return City;
            yield return Address;
            yield return PostalCode;
            yield return IsVerify;
        }
    }
}
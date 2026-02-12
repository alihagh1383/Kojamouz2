namespace Kojamouz.Domain.Institute
{
    public class InstituteEx : KojamouzEx;

    public class InstituteNotExist : InstituteEx;

    public class InstituteAddressIsEmpty : InstituteEx;
    public class InstituteAddressAddressIsEmpty : InstituteEx;
    public class InstituteAddressAddressMostBe4PartByCommas : InstituteEx;
    public class InstituteAddressPostalCodeIsEmpty : InstituteEx;
    public class InstituteAddressPostalCodeMostBeNumber : InstituteEx;

    public class InstituteIdIsEmpty : InstituteEx;
    public class InstituteOwnerIsEmpty : InstituteEx;
    public class InstituteNameIsEmpty : InstituteEx;

    public class InstituteLicenseIsEmpty : InstituteEx;
    public class InstituteLicenseFileIsEmpty : InstituteEx;
    public class InstituteLicenseCodeIsEmpty : InstituteEx;

    public class InstituteNotVerified : InstituteEx;
}

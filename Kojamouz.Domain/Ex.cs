namespace Kojamouz.Domain
{
    public class KojamouzEx : Exception;
    public class IsNotImage : KojamouzEx;
    public class UserNotInRole : KojamouzEx;
    public class PageMostBePositive : KojamouzEx;
    public class CountMostBePositive : KojamouzEx;
    public class FileNotImage : KojamouzEx;
}

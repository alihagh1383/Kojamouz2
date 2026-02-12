
using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Course.ValueObjects
{
    public class CourseTime : NonNullValueObject
    {
        public Days Day { get; private set; }
        public string Time { get; private set; } = string.Empty;
        public string Len { get; private set; } = string.Empty;

        private CourseTime() { }
        private CourseTime(Days day, string time, string len)
        {
            Day = day;
            Time = time;
            Len = len;
        }
        public static CourseTime TryCreate(Days day, string time, string len)
        {
            ushort[] t, l;
            try
            {
                t = [.. time.Split(':', 2).Select(p => Convert.ToUInt16(p))];
                l = [.. len.Split(':', 2).Select(p => Convert.ToUInt16(p))];
                if (t.Length != 2 || l.Length != 2)
                    throw new CourseHoldingTimeTimeMostBeTowPartByIntAndSplitByTowDot();
            }
            catch
            {
                throw new CourseHoldingTimeTimeMostBeTowPartByIntAndSplitByTowDot();
            }
            if (!(t[0] >= 0 && t[0] < 24 && t[1] >= 0 && t[1] < 60))
                throw new CourseHoldingTimeTimeAndLenMostBeBetween00_00And23_59();
            if (!(l[1] >= 0 && l[1] < 60))
                throw new CourseHoldingTimeLenMinutesMostBeBetween00And59();


            return new CourseTime(day, $"{t[0]}:{t[1]}", $"{l[0]}:{l[1]}");
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Day;
            yield return Time;
            yield return Len;
        }
    }

    public enum Days
    {
        Saturday = 0,
        Sunday = 1,
        Monday = 2,
        Tuesday = 3,
        Wednesday = 4,
        Thursday = 5,
        Friday = 6,
    }

}

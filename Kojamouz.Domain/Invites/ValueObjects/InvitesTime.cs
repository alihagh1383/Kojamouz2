using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Invites.ValueObjects
{
    public class InvitesTime : NonNullValueObject
    {
        public DateTime Value { get; private set; }
        private InvitesTime() { }
        private InvitesTime(DateTime time) => Value = time;

        public static InvitesTime TryCreate(DateTime time)
        {
            //Todo
            return new InvitesTime(time);
        }
        public static InvitesTime Create() => TryCreate(DateTime.UtcNow);

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

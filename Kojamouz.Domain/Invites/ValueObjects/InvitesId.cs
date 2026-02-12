using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Invites.ValueObjects
{
    public class InvitesId : NonNullValueObject
    {
        public Guid Value { get; private set; }
        private InvitesId() { }
        private InvitesId(Guid value) { Value = value; }
        public static InvitesId TryCreate(string value)
        {
            //Todo
            _ = Guid.TryParse(value, out Guid g);
            return new InvitesId(g);
        }
        public static InvitesId TryCreate(Guid value)
        {
            //Todo
            return new InvitesId(value);
        }

        public static InvitesId Create() => TryCreate(Guid.CreateVersion7());
        public override string ToString() => Value.ToString("N");

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

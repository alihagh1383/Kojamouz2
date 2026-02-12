using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Invites.ValueObjects
{
    public class InvitesInviter : NonNullValueObject
    {
        public string Value { get; private set; } = null!;
        private InvitesInviter() { }
        private InvitesInviter(string value) { Value = value; }

        public static InvitesInviter TryCreate(string name)
        {
            //Todo
            return new InvitesInviter(name);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }

        public static implicit operator InvitesInviter(string value) { return new InvitesInviter(value); }
        public static explicit operator string(InvitesInviter value) { return value.Value; }
    }
}

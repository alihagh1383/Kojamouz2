using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Invites.ValueObjects
{
    public class InvitesInvited : NonNullValueObject
    {
        public string Value { get; private set; } = null!;
        private InvitesInvited() { }
        private InvitesInvited(string value) { Value = value; }

        public static InvitesInvited TryCreate(string name)
        {
            //Todo
            return new InvitesInvited(name);
        }


        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }

        public static implicit operator InvitesInvited(string value) { return new InvitesInvited(value); }
        public static explicit operator string(InvitesInvited value) { return value.Value; }
    }
}

using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Chat.ValueObjects
{
    public class ChatTicketPrivate : NonNullValueObject
    {
        public Type Value { get; private set; }

        private ChatTicketPrivate() { }
        private ChatTicketPrivate(Type enumType) { Value = enumType; }

        public static ChatTicketPrivate TryCreate(Type enumType)
        {
            //Todo
            return new ChatTicketPrivate(enumType);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
    public enum Type { Ticket, Private }
}

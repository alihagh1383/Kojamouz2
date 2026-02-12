using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Chat.ValueObjects
{
    public class ChatTo : NonNullValueObject
    {
        public Guid Value { get; private set; }

        private ChatTo() { }
        private ChatTo(Guid value) { Value = value; }

        public static ChatTo TryCreate(Guid from)
        {
            //Todo
            return new ChatTo(from);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

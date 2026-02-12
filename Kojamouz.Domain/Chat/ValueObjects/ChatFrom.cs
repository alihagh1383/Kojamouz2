using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Chat.ValueObjects
{
    public class ChatFrom : NonNullValueObject
    {
        public Guid Value { get; private set; }

        private ChatFrom() { }
        private ChatFrom(Guid value) { Value = value; }

        public static ChatFrom TryCreate(Guid from)
        {
            //Todo
            return new ChatFrom(from);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

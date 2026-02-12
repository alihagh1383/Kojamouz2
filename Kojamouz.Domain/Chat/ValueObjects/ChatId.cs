using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Chat.ValueObjects
{
    public class ChatId : NonNullValueObject
    {
        public Guid Value { get; private set; }
        private ChatId() { }
        private ChatId(Guid value) { Value = value; }
        public static ChatId TryCreate(string value)
        {
            //Todo
            _ = Guid.TryParse(value, out Guid g);
            return new ChatId(g);
        }
        public static ChatId TryCreate(Guid value)
        {
            //Todo
            return new ChatId(value);
        }

        public static ChatId Create() => TryCreate(Guid.CreateVersion7());
        public override string ToString() => Value.ToString("N");

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

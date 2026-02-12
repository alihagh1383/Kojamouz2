using Kojamouz.Domain.Chat.ValueObjects;

namespace Kojamouz.Domain.Chat
{
    public class ChatModel
    {
        private ChatModel() { }
        public ChatId Id { get; private set; }
        public ChatTicketPrivate TicketOrPrivate { get; private set; }
        public ChatFrom From { get; private set; }
        public ChatTo To { get; private set; }
        public IReadOnlyCollection<ChatMessege> Messeges { get; private set; } = [];
        public Guid id
        {
            get => Id.Value;
            private set { Id = ChatId.TryCreate(value); }
        }
        private ChatModel(ChatId id,
            ChatTicketPrivate ticketOrPrivate,
            ChatFrom from,
            ChatTo to,
            ChatMessege messege)
        {
            Id = id;
            TicketOrPrivate = ticketOrPrivate;
            From = from;
            To = to;

            List<ChatMessege> listMessages = Messeges.ToList();
            listMessages.Add(messege);
            Messeges = listMessages.AsReadOnly();
        }

        public static ChatModel Create(ChatId id,
            ChatTicketPrivate ticketOrPrivate,
            ChatFrom from,
            ChatTo to,
            ChatMessege messege)
        {
            //Todo
            return new ChatModel(id, ticketOrPrivate, from, to, messege);
        }

        public async Task AddMesseges(ChatMessege messege, IChatRepo chatRepo, CancellationToken cancellationToken)
        {

            await chatRepo.AddMessegesAsync(messege, Id, cancellationToken);
        }
    }
}

using Kojamouz.Domain.Chat.ValueObjects;

namespace Kojamouz.Domain.Chat
{
    public interface IChatRepo
    {
        public Task<ChatModel> GetAsync(ChatId id, CancellationToken cancellationToken);
        public Task<ChatModel[]> GetUserChatAsync(Guid id, CancellationToken cancellationToken);
        public Task<ChatMessege[]> GetChatMessageAsync(ChatId id, int index, CancellationToken cancellationToken);
        public Task AddAsync(ChatModel model, CancellationToken cancellationToken);
        public Task AddMessegesAsync(ChatMessege Messege, ChatId id, CancellationToken cancellationToken);
        public Task<bool> ExistAsync(ChatId id, CancellationToken cancellationToken);
        public Task<IEnumerable<ChatModel>> GetAllAsync(int page, int count, CancellationToken cancellationToken);
        public Task<bool> ChatIsForUserAsync(ChatId id, Guid userId, CancellationToken cancellationToken);
        public Task<bool> UserExistChatAsync(Guid userId, CancellationToken cancellationToken);
        public Task<ChatModel> GetAsync(Guid form, Guid to, CancellationToken cancellationToken);
        public Task SaveChange();
    }
}

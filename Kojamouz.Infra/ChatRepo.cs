using Kojamouz.Domain.Chat;
using Kojamouz.Domain.Chat.ValueObjects;
using MongoDB.Driver;

namespace Kojamouz.Infra
{
    public class ChatRepo(IMongoDatabase database) : IChatRepo
    {
        readonly IMongoCollection<ChatModel> models = database.GetCollection<ChatModel>("Chats");

        public async Task AddAsync(ChatModel model, CancellationToken cancellationToken) =>
            await models.InsertOneAsync(model, new(), cancellationToken);

        public async Task AddMessegesAsync(ChatMessege Messege, ChatId id, CancellationToken cancellationToken) =>
            await models.UpdateOneAsync(p => p.Id == id, Builders<ChatModel>.Update.AddToSet(p => p.Messeges, Messege), cancellationToken: cancellationToken);

        public async Task<bool> ExistAsync(ChatId id, CancellationToken cancellationToken) =>
             await models.Find(p => p.Id == id).AnyAsync();
        public async Task<bool> UserExistChatAsync(Guid userId, CancellationToken cancellationToken) =>
            await models.Find
            (
                Builders<ChatModel>.Filter
                .Or(
                    Builders<ChatModel>.Filter.Eq(p => p.From.Value, userId),
                    Builders<ChatModel>.Filter.Eq(p => p.To.Value, userId)
                    )
             ).AnyAsync(cancellationToken);

        public async Task<bool> ChatIsForUserAsync(ChatId id, Guid userId, CancellationToken cancellationToken) =>
          await models.Find(
            Builders<ChatModel>.Filter.And(
                Builders<ChatModel>.Filter.Eq(p => p.Id, id),
                Builders<ChatModel>.Filter.Or(
                    Builders<ChatModel>.Filter.Eq(p => p.From.Value, userId),
                    Builders<ChatModel>.Filter.Eq(p => p.To.Value, userId))
                )).AnyAsync(cancellationToken);

        public async Task<ChatModel> GetAsync(Guid form, Guid to, CancellationToken cancellationToken) =>
          await models.Find(
            Builders<ChatModel>.Filter.And(
                Builders<ChatModel>.Filter.Or(
                    Builders<ChatModel>.Filter.Eq(p => p.From.Value, form),
                    Builders<ChatModel>.Filter.Eq(p => p.To.Value, form)),
                Builders<ChatModel>.Filter.Or(
                    Builders<ChatModel>.Filter.Eq(p => p.From.Value, to),
                    Builders<ChatModel>.Filter.Eq(p => p.To.Value, to))
                )).FirstOrDefaultAsync(cancellationToken);

        public async Task<IEnumerable<ChatModel>> GetAllAsync(int page, int count, CancellationToken cancellationToken) =>
            await models.Find(Builders<ChatModel>.Filter.Empty).
            Skip(page * count).
            Limit(count).
            Project<ChatModel>(Builders<ChatModel>.
               Projection.Exclude(c => c.Messeges)).
                     ToListAsync(cancellationToken);

        public async Task<ChatModel> GetAsync(ChatId id, CancellationToken cancellationToken) =>
            await models.Find(p => p.Id == id).
            Project<ChatModel>(Builders<ChatModel>.
                Projection.Exclude(c => c.Messeges)).
                 FirstOrDefaultAsync(cancellationToken);

        public async Task<ChatMessege[]> GetChatMessageAsync(ChatId id, int index, CancellationToken cancellationToken) =>
           [.. await models.Find(Builders<ChatModel>.Filter.Eq(p => p.Id, id)).
            Project(c => c.Messeges.Skip(index).Take(10)).
            FirstOrDefaultAsync(cancellationToken)];

        public async Task<ChatModel[]> GetUserChatAsync(Guid id, CancellationToken cancellationToken) =>
        [..  await models.Find(
            Builders<ChatModel>.Filter.Or(
                Builders<ChatModel>.Filter.Eq(p => p.From.Value, id),
                Builders<ChatModel>.Filter.Eq(p => p.To.Value, id))
                ).
            Project<ChatModel>(Builders<ChatModel>.
               Projection.Exclude(c => c.Messeges)).
                    ToListAsync(cancellationToken)];



        public Task SaveChange() => Task.CompletedTask;
    }
}

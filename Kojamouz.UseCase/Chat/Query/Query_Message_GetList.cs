using Kojamouz.Domain.Chat;
using Kojamouz.Domain.Chat.ValueObjects;
using Kojamouz.UseCase._Base;
using static Kojamouz.UseCase.Chat.Ex;

namespace Kojamouz.UseCase.Chat.Query
{
    public record QueryMessageGetList
    (
        string ChatId,
        string UserId,
        int index = 0
    ) : IRequest<QueryMessageGetListDTO>;

    public class QueryMessageGetListHandler(UserHasRole userHasRole, IChatRepo chatRepo) : IRequestHandler<QueryMessageGetList, QueryMessageGetListDTO>
    {
        public async Task<QueryMessageGetListDTO> Request(QueryMessageGetList request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            ChatId chatId = ChatId.TryCreate(request.ChatId);

            if (!await chatRepo.ChatIsForUserAsync(chatId, userId, ctx))
                throw new ChatNotHasUserValid();
            if (! await userHasRole.ValidUser(userId, ctx))
                throw new UserNotValid();

            ChatMessege[] messege = await chatRepo.GetChatMessageAsync(chatId, request.index, ctx);

            return new QueryMessageGetListDTO
                ([..
                messege.Select
                (m =>
                new QueryMessageGetListDTOItem
                    (
                    m.Message.ToString(),
                    m.Files.Select(f => f.ToString()).ToList(),
                    m.DateTime
                    )
                )
                ]);

        }
    }

    public record QueryMessageGetListDTO(ICollection<QueryMessageGetListDTOItem> Message);
    public record QueryMessageGetListDTOItem
        (
        string Message,
        ICollection<string> Files,
        DateTime DateTime
        );
}

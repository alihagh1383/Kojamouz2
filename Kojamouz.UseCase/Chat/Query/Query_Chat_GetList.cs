using Kojamouz.Domain.Chat;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.Chat.Query;

public record QueryChatGetList
(
    string UserId
) : IRequest<QueryChatGetListDTO>;


public class QueryChatGetListHandler(UserHasRole userHasRole, IChatRepo chatRepo) : IRequestHandler<QueryChatGetList, QueryChatGetListDTO>
{
    public async Task<QueryChatGetListDTO> Request(QueryChatGetList request, CancellationToken ctx = default)
    {
        Guid userId = Guid.Parse(request.UserId);

        if (! await userHasRole.ValidUser(userId, ctx))
            throw new UserNotValid();

        ChatModel[] listChat = await chatRepo.GetUserChatAsync(userId, ctx);

        return new QueryChatGetListDTO
            ([..
            listChat.Select(i =>
            new QueryChatGetListDTOItem
            (
                i.id.ToString(),
                i.To.ToString(),
                i.From.ToString(),
                userHasRole.GetUser
                (
                    (i.From.Value == userId)? i.To.Value: i.From.Value)!.Result.Id
                )
            )
                ]);
    }
}

public record QueryChatGetListDTO(ICollection<QueryChatGetListDTOItem> Chats);
public record QueryChatGetListDTOItem
    (
    string Id,
    string To,
    string form,
    string nameTo
    );

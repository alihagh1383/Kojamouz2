using Kojamouz.Domain._Base;
using Kojamouz.Domain.Chat;
using Kojamouz.Domain.Chat.ValueObjects;
using Kojamouz.UseCase._Base;

namespace Kojamouz.UseCase.Chat.Command
{
    public record CommandChatSendMessage
    (
        string UserId,
        string To,
        string Message,
        ICollection<Stream> Files
    ) : IRequest;

    public class CommandChatSendMessagetHandler(UserHasRole userHasRole, IChatRepo chatRepo, IFileRepo fileRepo) : IRequestHandler<CommandChatSendMessage>
    {
        public async Task Request(CommandChatSendMessage request, CancellationToken ctx = default)
        {
            Guid userId = Guid.Parse(request.UserId);
            if (! await userHasRole.ValidUser(userId, ctx))
                throw new UserNotValid();


            if (string.IsNullOrEmpty(request.To))
            {
                //Ticket
            }
            else
            {
                Guid To = Guid.Parse(request.To);
                if (! await userHasRole.ValidUser(To, ctx))
                    throw new UserNotValid();

                ChatMessege messege = ChatMessege.TryCreate(DateTime.UtcNow, request.Message);
                foreach (var item in request.Files)
                {
                    await messege.AddFiles(item, fileRepo);
                }

                if (await chatRepo.UserExistChatAsync(userId, ctx))
                {
                    ChatModel chat = await chatRepo.GetAsync(userId, To, ctx);
                    await chat.AddMesseges(messege, chatRepo, ctx);
                    return;
                }

                ChatId id = ChatId.Create();
                ChatFrom from = ChatFrom.TryCreate(userId);
                ChatTo to = ChatTo.TryCreate(To);
                ChatTicketPrivate ticketPrivate = ChatTicketPrivate.TryCreate(Kojamouz.Domain.Chat.ValueObjects.Type.Private);

                ChatModel newChat = ChatModel.Create(id, ticketPrivate, from, to, messege);

                await chatRepo.AddAsync(newChat, ctx);
            }

        }
    }
}

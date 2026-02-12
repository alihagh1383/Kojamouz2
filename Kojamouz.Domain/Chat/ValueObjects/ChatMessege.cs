using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Chat.ValueObjects
{
    public class ChatMessege : NonNullValueObject
    {
        public string Message { get; private set; }
        public DateTime DateTime { get; private set; }
        public IReadOnlyCollection<string> Files { get; private set; } = [];
        private ChatMessege() { }
        private ChatMessege(DateTime date, string message) { DateTime = date; Message = message; }

        public static ChatMessege TryCreate(DateTime date, string message)
        {
            //Todo
            return new ChatMessege(date, message);
        }

        public async Task AddFiles(Stream file, IFileRepo fileRepo)
        {
            var nameFile = await fileRepo.UplaodFile(file);

            List<string> listFiles = Files.ToList();
            listFiles.Add(nameFile);
            Files = listFiles.AsReadOnly();
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Message;
            yield return DateTime;
            yield return Files;
        }
    }
}

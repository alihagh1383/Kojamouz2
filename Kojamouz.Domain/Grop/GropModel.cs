using Kojamouz.Domain.Chat.ValueObjects;
using Kojamouz.Domain.Grop.ValueObjects;

namespace Kojamouz.Domain.Grop
{
    public class GropModel
    {
        private GropModel() { }
        public GropId Id { get; private set; }
        public GropName Name { get; private set; }
        public GropLogo Logo { get; private set; }
        public IReadOnlyCollection<Guid> Users { get; private set; } = [];
        public IReadOnlyCollection<Guid> Admins { get; private set; } = [];
        public IReadOnlyCollection<ChatMessege> Messeges { get; private set; } = [];
        public Guid id
        {
            get => Id.Value;
            private set { Id = GropId.TryCreate(value); }
        }
        private GropModel(GropId id,
            GropName name,
            GropLogo logo,
            Guid admins)
        {
            Id = id;
            Name = name;
            Logo = logo;

            List<Guid> adminList = Admins.ToList() ?? [];
            adminList.Add(admins);
            Admins = adminList.AsReadOnly();
        }

        public static GropModel TryCreate(GropId id,
            GropName name,
            GropLogo logo,
            Guid admins)
        {
            //Todo
            return new GropModel(id, name, logo, admins);
        }

        public void AddUser(Guid user)
        {
            List<Guid> list = Users?.ToList() ?? [];
            list.Add(user);
            Users = list.AsReadOnly();
        }
        public void AddAdmin(Guid admin)
        {
            List<Guid> list = Admins?.ToList() ?? [];
            list.Add(admin);
            Admins = list.AsReadOnly();
        }
        public void AddMessege(ChatMessege messeges)
        {
            List<ChatMessege> list = Messeges?.ToList() ?? [];
            list.Add(messeges);
            Messeges = list.AsReadOnly();
        }
    }
}


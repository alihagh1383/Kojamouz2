using Kojamouz.Domain.Invites.ValueObjects;
using Kojamouz.Domain.Transients.ValueObjects;

namespace Kojamouz.Domain.Invites
{
    public class InvitesModel
    {
        private InvitesModel() { }
        public InvitesId Id { get; private set; }
        public InvitesInviter Inviter { get; private set; }
        public InvitesInvited Invited { get; private set; }
        public IReadOnlyCollection<TransintsId> Transints { get; private set; } = [];
        public InvitesTime Time { get; private set; }
        public Guid id
        {
            get => Id.Value;
            private set { Id = InvitesId.TryCreate(value); }
        }
        private InvitesModel(InvitesId id,
            InvitesInviter inviter,
            InvitesInvited invited,
            TransintsId transints,
            InvitesTime time)
        {
            Id = id;
            Inviter = inviter;
            Invited = invited;
            Time = time;

            List<TransintsId> listTransints = Transints.ToList();
            listTransints.Add(transints);
            Transints = listTransints.AsReadOnly();
        }

        public static InvitesModel Create(InvitesId id,
            InvitesInviter inviter,
            InvitesInvited invited,
            TransintsId transints,
            InvitesTime time)
        {
            return new InvitesModel(id, inviter, invited, transints, time);
        }
        public void AddTransints(TransintsId transints)
        {
            List<TransintsId> listTransints = Transints.ToList();
            listTransints.Add(transints);
            Transints = listTransints.AsReadOnly();
        }
    }
}

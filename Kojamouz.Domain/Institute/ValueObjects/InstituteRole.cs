using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Institute.ValueObjects
{
    public class InstituteRole : NonNullValueObject
    {
        public IReadOnlyCollection<Guid> Users { get; private set; } = [];
        public IReadOnlyCollection<RoleType> RoleTypes { get; private set; } = [];

        public InstituteRole()
        {
        }

        public void AddRole(Guid guid, RoleType role)
        {
            List<Guid> listUsers = Users.ToList();
            listUsers.Add(guid);
            Users = listUsers.AsReadOnly();

            List<RoleType> listRoleTypes = RoleTypes.ToList();
            listRoleTypes.Add(role);
            RoleTypes = listRoleTypes.AsReadOnly();
        }

        public RoleType GetRole(Guid id)
        {
            (int Index, Guid Item) item = Users.Index().FirstOrDefault(p => p.Item == id);
            return item == default ? RoleType.None : RoleTypes.ElementAt(item.Index);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Users;
            yield return RoleTypes;
        }
    }

    public enum RoleType
    {
        Owner,
        None
    }
}
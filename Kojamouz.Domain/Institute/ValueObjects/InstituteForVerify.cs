using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Institute.ValueObjects
{
    public class InstituteForVerify : NonNullValueObject
    {
        public bool SubmitForVerify { get; private set; } = false;
        public string Message { get; private set; } = string.Empty;
        public bool AdminSubmit { get; private set; } = false;
        public Guid AdminId { get; private set; }
        public InstituteForVerify() { }

        public static InstituteForVerify TryCreate()
        {
            //Todo
            return new InstituteForVerify();
        }
        public void SetForSubmit() { SubmitForVerify = true; Message = string.Empty; AdminSubmit = false; }
        public void SetAdminSubmit(Guid admin) { AdminId = admin; AdminSubmit = true; Message = string.Empty; SubmitForVerify = false; }
        public void SetAdminFailed(string message, Guid admin) { AdminId = admin; AdminSubmit = false; Message = message; SubmitForVerify = false; }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return SubmitForVerify;
            yield return Message;
            yield return AdminSubmit;
            yield return AdminId;
        }
    }
}

using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.CourseBase.ValueObjects
{
    public class CourseBaseAdminVerify : NonNullValueObject
    {
        public bool Value { get; private set; } = false;
        public Guid Admin { get; private set; } = Guid.Empty;
        private CourseBaseAdminVerify() { }
        private CourseBaseAdminVerify(bool isPayed, Guid admin)
        {
            Value = isPayed;
            Admin = admin;
        }
        public static CourseBaseAdminVerify TryCreate(bool isPayed, Guid admin)
        {
            //Todo
            return new CourseBaseAdminVerify(isPayed, admin);
        }

        public void Set() => this.Value = !this.Value;

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

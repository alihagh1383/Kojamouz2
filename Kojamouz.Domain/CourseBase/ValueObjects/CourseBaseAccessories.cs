using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.CourseBase.ValueObjects
{
    public class CourseBaseAccessories : NonNullValueObject
    {
        public IReadOnlyCollection<string> Value { get; private set; } = [];

        public CourseBaseAccessories() { }
        public void AddAccessory(string accessory)
        {
            if (!string.IsNullOrWhiteSpace(accessory))
            {
                List<string> listAccessories = Value.ToList();
                listAccessories.Add(accessory);
                Value = listAccessories.AsReadOnly();
            }
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

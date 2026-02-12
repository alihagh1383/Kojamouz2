using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.CourseBase.ValueObjects
{
    public class CourseBaseBuyableItems : NonNullValueObject
    {
        public IReadOnlyCollection<string> Names { get; private set; } = [];
        public IReadOnlyCollection<int> Prices { get; private set; } = [];

        public CourseBaseBuyableItems() { }

        public void AddItems(string name, int price)
        {

            if (!string.IsNullOrWhiteSpace(name))
            {
                List<string> listNames = Names.ToList();
                listNames.Add(name);
                Names = listNames.AsReadOnly();

                List<int> listPrices = Prices.ToList();
                listPrices.Add(price);
                Prices = listPrices.AsReadOnly();
            }
            else
            {
                //Todo
            }
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Names;
            yield return Prices;
        }
    }
}

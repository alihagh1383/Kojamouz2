using Kojamouz.Domain.Transients.ValueObjects;

namespace Kojamouz.Domain.Transients
{
    public class TransientsModel
    {
        private TransientsModel() { }
        private TransientsModel(
            TransintsId id,
            TransintsFrom from,
            TransintsPrice price,
            TransientsTime time,
            TransintsTo to,
            TransintsInOutMove inOutMove)
        {
            Id = id;
            Price = price;
            To = to;
            Time = time;
            InOutMove = inOutMove;
            From = from;
        }
        public TransintsId Id { get; private set; }
        public TransintsFrom From { get; private set; }
        public TransintsPrice Price { get; private set; }
        public TransientsTime Time { get; private set; }
        public TransintsTo To { get; private set; }
        public TransintsInOutMove InOutMove { get; private set; }
        public Guid id
        {
            get => Id.Value;
            private set { Id = TransintsId.TryCreate(value); }
        }
        public static TransientsModel Create(
            TransintsId id,
            TransintsFrom from,
            TransintsPrice price,
            TransintsTo to,
            TransintsInOutMove inOutMove)
        {
            //Todo
            return new TransientsModel(id, from, price, TransientsTime.Create(), to, inOutMove);
        }
    }
}


using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Transients.ValueObjects
{
    public class TransintsInOutMove : NonNullValueObject
    {
        public Type Value { get; private set; }

        private TransintsInOutMove() { }
        private TransintsInOutMove(Type enumType) => Value = enumType;

        public static TransintsInOutMove TryCreate(Type enumType)
        {
            //Todo
            return new TransintsInOutMove(enumType);
        }


        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
    public enum Type { In, Out, Move }
}

using System.Reflection;

namespace Kojamouz.Domain._Base
{
    public abstract class NullableValueObject<T> where T : NullableValueObject<T>
    {
        public bool IsNull { get; private set; }
        public static T CreateEmpty()
        {
            ConstructorInfo ctor = typeof(T).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public, null, Type.EmptyTypes, null)
                       ?? throw new InvalidOperationException($"{typeof(T).Name} must have a private parameterless constructor.");
            T instance = (T)ctor.Invoke(null);
            instance.IsNull = true;
            return instance;
        }
        protected abstract IEnumerable<object?> GetEqualityComponents();

        public override bool Equals(object obj)
        {
            if (obj == null || obj.GetType() != GetType())
            {
                return false;
            }

            NullableValueObject<T> other = (NullableValueObject<T>)obj;
            return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
        }

        public override int GetHashCode()
        {
            return GetEqualityComponents()
                .Select(x => x != null ? x.GetHashCode() : 0)
                .Aggregate((x, y) => x ^ y);
        }

        public static bool operator ==(NullableValueObject<T> left, NullableValueObject<T> right)
        {
            if (ReferenceEquals(left, null) ^ ReferenceEquals(right, null))
            {
                return false;
            }
            return ReferenceEquals(left, null) || left.Equals(right);
        }

        public static bool operator !=(NullableValueObject<T> left, NullableValueObject<T> right)
        {
            return !(left == right);
        }
    }
    public abstract class NonNullValueObject
    {
        protected abstract IEnumerable<object?> GetEqualityComponents();

        public override bool Equals(object obj)
        {
            if (obj == null || obj.GetType() != GetType())
            {
                return false;
            }

            NonNullValueObject other = (NonNullValueObject)obj;
            return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
        }

        public override int GetHashCode()
        {
            return GetEqualityComponents()
                .Select(x => x != null ? x.GetHashCode() : 0)
                .Aggregate((x, y) => x ^ y);
        }

        public static bool operator ==(NonNullValueObject left, NonNullValueObject right)
        {
            if (ReferenceEquals(left, null) ^ ReferenceEquals(right, null))
            {
                return false;
            }
            return ReferenceEquals(left, null) || left.Equals(right);
        }

        public static bool operator !=(NonNullValueObject left, NonNullValueObject right)
        {
            return !(left == right);
        }
    }
}

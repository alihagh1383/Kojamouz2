using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.UserCourse.ValueObjects
{
    public class UserCourseScore : NullableValueObject<UserCourseScore>
    {
        public double? Value { get; private set; }

        public UserCourseScore() { }
        private UserCourseScore(double score) => Value = score;

        public static UserCourseScore TryCreate(double score)
        {
            //Todo
            return new UserCourseScore(score);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

using Kojamouz.Domain.Course.ValueObjects;
using Kojamouz.Domain.UserCourse.ValueObjects;

namespace Kojamouz.Domain.UserCourse
{
    public class UserCourseModel
    {
        private UserCourseModel() { }
        public UserCourseId Id { get; private set; }
        public Guid User { get; private set; }
        public CourseId Course { get; private set; }
        public UserCourseInsVerify InsVerify { get; private set; } = UserCourseInsVerify.TryCreate(false);
        public UserCoursePrice Price { get; private set; }
        public IReadOnlyCollection<UserCoursePresent>? Presents { get; private set; } = [];
        public UserCourseScore Score { get; private set; } = new();
        public Guid id
        {
            get => Id.Value;
            private set { Id = UserCourseId.TryCreate(value); }
        }
        private UserCourseModel(UserCourseId id, Guid user, UserCoursePrice price, CourseId course)
        {
            Id = id;
            User = user;
            Price = price;
            Course = course;
        }

        public static UserCourseModel Create(UserCourseId id, Guid user, UserCoursePrice price, CourseId course)
        {
            return new UserCourseModel(id, user, price, course);
        }
        public void AddPresents(UserCoursePresent presents)
        {
            List<UserCoursePresent> listPresents = Presents.ToList();
            listPresents.Add(presents);
            Presents = listPresents.AsReadOnly();
        }
        public void AddScore(UserCourseScore score)
        {
            Score = score;
        }

    }
}

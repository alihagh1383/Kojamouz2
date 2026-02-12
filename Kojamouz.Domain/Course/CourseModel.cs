using Kojamouz.Domain.Course.ValueObjects;
using Kojamouz.Domain.CourseBase.ValueObjects;
using Kojamouz.Domain.Institute.ValueObjects;
using Kojamouz.Domain.Location.ValueObjects;

namespace Kojamouz.Domain.Course
{
    public class CourseModel
    {
        private CourseModel() { }
        private CourseModel(CourseId id,
            CourseBaseId BaseId,
            CourseName name,
            InstituteId owner,
            CoursePrice price,
            LocationId locationId,
           Guid teacherId)
        {
            Id = id;
            this.BaseId = BaseId;
            Name = name;
            Owner = owner;
            Price = price;
            LocationId = locationId;
            TeacherId = teacherId;
        }
        public CourseId Id { get; private set; }
        public CourseBaseId BaseId { get; private set; }
        public CourseName Name { get; private set; }
        public InstituteId Owner { get; private set; }
        public CourseModelFiles Files { get; private set; } = new();
        public IReadOnlyCollection<CourseTime> Times { get; private set; } = [];
        public CoursePrice Price { get; private set; }
        public LocationId LocationId { get; private set; }
        public Guid TeacherId { get; private set; }
        public Guid id
        {
            get => Id.Value;
            private set { Id = CourseId.TryCreate(value); }
        }
        public static CourseModel Create(
           CourseId id,
             CourseBaseId baseId,
           CourseName name,
           InstituteId owner,
           CoursePrice price,
           LocationId locationId,
           Guid teacherId)
        {
            return new CourseModel(id, baseId, name, owner, price, locationId, teacherId);
        }
        public async Task AddTime(CourseTime time, ICourseRepo courseRepo, CancellationToken cancellation)
        {
            List<CourseTime> listTimes = Times.ToList() ?? [];
            listTimes.Add(time);
            Times = listTimes.AsReadOnly();
            await courseRepo.Update(Id, Times, cancellation);
        }
        public async Task AddFileAsync(CourseModelFiles files, ICourseRepo courseRepo, CancellationToken cancellation)
        {
            Files = files;
            await courseRepo.Update(Id, Files, cancellation);
        }
    }
}


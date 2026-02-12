using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Course.ValueObjects
{
    public class CourseModelFiles : NonNullValueObject
    {
        public IReadOnlyCollection<string> Images { get; private set; } = [];
        public CourseModelFiles() { }
        private CourseModelFiles(string image)
        {
            List<string> listImages = Images.ToList();
            listImages.Add(image);
            Images = listImages.AsReadOnly();
        }

        public static CourseModelFiles TryCreate(string image)
        {
            //Todo
            return new CourseModelFiles(image);
        }
        public void AddImage(string image)
        {
            if (!string.IsNullOrWhiteSpace(image))
            {
                List<string> listImages = Images.ToList();
                listImages.Add(image);
                Images = listImages.AsReadOnly();
            }
        }
        public void SetFirstImage(int index)
        {
            List<string> a = Images.ToList();
            string item = a[index];
            a.RemoveAt(index);
            a.Insert(0, item);
            Images = a;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Images;
        }
    }
}

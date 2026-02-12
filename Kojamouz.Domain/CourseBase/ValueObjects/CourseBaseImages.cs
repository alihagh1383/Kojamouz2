using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.CourseBase.ValueObjects
{
    public class CourseBaseImages : NonNullValueObject
    {
        public IReadOnlyCollection<string> Image { get; private set; } = [];
        public CourseBaseImages() { }
        public void AddImage(string image)
        {
            if (!string.IsNullOrWhiteSpace(image))
            {
                List<string> listImages = Image.ToList() ?? [];
                listImages.Add(image);
                Image = listImages.AsReadOnly();
            }
            else
            {
                //Todo
            }
        }
        public void SetFirstImage(int index)
        {
            List<string> a = Image.ToList();
            string item = a[index];
            a.RemoveAt(index);
            a.Insert(0, item);
            Image = a;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Image;
        }
    }
}

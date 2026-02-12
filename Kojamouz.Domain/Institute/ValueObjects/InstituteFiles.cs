using Kojamouz.Domain._Base;

namespace Kojamouz.Domain.Institute.ValueObjects
{
    public class InstituteFiles : NullableValueObject<InstituteFiles>
    {
        public string? Logo { get; private set; }
        public IReadOnlyCollection<string> Image { get; private set; } = [];

        public InstituteFiles() { }
        private InstituteFiles(string image)
        {
            List<string> listImages = Image.ToList();
            listImages.Add(image);
            Image = listImages.AsReadOnly();
        }

        public static InstituteFiles TryCreate(string image)
        {
            //Todo
            return new InstituteFiles(image);
        }
        public void SetLogo(string logo)
        {
            if (!string.IsNullOrWhiteSpace(logo)) Logo = logo;
        }
        public void AddImage(string image)
        {
            if (!string.IsNullOrWhiteSpace(image))
            {
                List<string> listImages = Image.ToList();
                listImages.Add(image);
                Image = listImages.AsReadOnly();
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
            yield return Logo;
            yield return Image;
        }
    }
}

namespace Kojamouz.Domain._Base
{
    public interface IFileRepo
    {
        public Task<string> UplaodImage(Stream stream);
        public Task<string> UplaodFile(Stream stream);
    }
}

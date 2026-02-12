using Kojamouz.Domain;
using Kojamouz.Domain._Base;
using MimeDetective;

namespace Kojamouz.Infra;

public class FileRepo : IFileRepo
{
    private static IContentInspector inspector = new ContentInspectorBuilder() { Definitions = MimeDetective.Definitions.DefaultDefinitions.All() }.Build();
    private static IContentInspector Biginspector = new ContentInspectorBuilder() { Definitions = new MimeDetective.Definitions.ExhaustiveBuilder() { UsageType = MimeDetective.Definitions.Licensing.UsageType.PersonalNonCommercial }.Build() }.Build();
    private static string[] images = ["bmp", "gif", "ico", "jpeg", "jpg", "png", "psd", "tiff","svg"];
    public FileRepo()
    {
        if (!Directory.Exists("files")) Directory.CreateDirectory("files");
    }
    private string path(string path) => Path.Combine("files", path);
    public async Task<string> UplaodImage(Stream stream)
    {
        var name = MrX.Web.Security.Random.String(15, true, false, true);

        byte[] buffer = new byte[8];
        stream.ReadExactly(buffer);
        string header = Convert.ToHexString(buffer);

        var Results = inspector.Inspect(stream);
        var ResultsByFileExtension = Results.ByFileExtension();
        if (!ResultsByFileExtension.Any(p => images.Contains(p.Extension.ToLower())))
            throw new FileNotImage();

        name += "." + ResultsByFileExtension.First().Extension;

        var file = File.OpenWrite(path(name));
        await stream.CopyToAsync(file);
        await stream.FlushAsync();
        stream.Close();

        return name;
    }
    public async Task<string> UplaodFile(Stream stream)
    {
        var name = MrX.Web.Security.Random.String(15, true, false, true);

        var Results = Biginspector.Inspect(stream);
        var ResultsByFileExtension = Results.ByFileExtension();

        name += "." + ResultsByFileExtension.First().Extension;

        var file = File.OpenWrite(path(name));

        await stream.CopyToAsync(file);
        await stream.FlushAsync();
        stream.Close();

        return name;
    }
}
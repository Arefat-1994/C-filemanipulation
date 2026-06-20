using System.IO;
using System.Threading.Tasks;

public static class MultimediaModule
{
    public static async Task SaveFileAsync(string path, byte[] data)
    {
        await File.WriteAllBytesAsync(path, data);
    }

    public static async Task<byte[]> LoadFileAsync(string path)
    {
        return await File.ReadAllBytesAsync(path);
    }
}

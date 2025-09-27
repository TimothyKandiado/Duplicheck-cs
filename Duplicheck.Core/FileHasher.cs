using System.Security.Cryptography;

namespace Duplicheck.Core;

internal static class FileHasher
{
    public static string ComputeHash(string filePath)
    {
        using var md5 = MD5.Create();
        using var stream = File.OpenRead(filePath);
        
        var hash = md5.ComputeHash(stream);
        var hashString = BitConverter.ToString(hash).Replace("-", string.Empty);

        return hashString;
    }
}
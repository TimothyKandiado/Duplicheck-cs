using System.Security.Cryptography;

namespace Duplicheck.Core;

internal static class FileHasher
{
    public static string ComputeHash(string filePath)
    {
        const int chunkSize = 5 * 1024 * 1024; // 5MB
        const long minFileSize = 30L * 1024 * 1024;
        
        using var hashAlgorithm = SHA256.Create();
        using var stream = File.OpenRead(filePath);

        if (stream.Length < minFileSize)
        {
            var hash = hashAlgorithm.ComputeHash(stream);
            var hashString = BitConverter.ToString(hash).Replace("-", string.Empty);

            return hashString;
        }
        
        byte[] buffer = new byte[chunkSize];
        
        // First 5 MB
        stream.Seek(0, SeekOrigin.Begin);
        int bytesRead = stream.Read(buffer, 0, chunkSize);
        hashAlgorithm.TransformBlock(buffer, 0, bytesRead, buffer, 0);
        
        // Middle 5 MB
        long middlePos = (stream.Length / 2) - (chunkSize / 2);
        stream.Seek(middlePos, SeekOrigin.Begin);
        bytesRead = stream.Read(buffer, 0, chunkSize);
        hashAlgorithm.TransformBlock(buffer, 0, bytesRead, buffer, 0);
        
        // Last 5 MB
        long lastPos = stream.Length - chunkSize;
        if (lastPos < 0) lastPos = 0;
        
        stream.Seek(lastPos, SeekOrigin.Begin);
        bytesRead = stream.Read(buffer, 0, chunkSize);
        hashAlgorithm.TransformFinalBlock(buffer, 0, bytesRead);
        
        return BitConverter.ToString(hashAlgorithm.Hash!).Replace("-", "").ToLowerInvariant();
    }
}
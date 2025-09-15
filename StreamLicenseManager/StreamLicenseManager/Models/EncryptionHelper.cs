using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace StreamLicenseManager.Models;

public static class EncryptionHelper
{                                                           //   pkcfwqybccvvnyndqnyvsykayebxdfnt
    private static readonly byte[] Key = Encoding.UTF8.GetBytes("pkcfwqybccvvnyndqnyvsykayebxdfnt"); // 32 bytes
    private static readonly byte[] IV = Encoding.UTF8.GetBytes("pyzbfrfbubmdqmid"); // 16 bytes



    public static string Encrypt<T>(T obj)
    {
        var json = JsonSerializer.Serialize(obj);
        using var aes = Aes.Create();
        aes.Key = Key;
        aes.IV = IV;
        var encryptor = aes.CreateEncryptor();
        var bytes = Encoding.UTF8.GetBytes(json);
        var encrypted = encryptor.TransformFinalBlock(bytes, 0, bytes.Length);
        return Convert.ToBase64String(encrypted);
    }

    public static T Decrypt<T>(string encrypted)
    {
        using var aes = Aes.Create();
        aes.Key = Key;
        aes.IV = IV;
        var decryptor = aes.CreateDecryptor();
        var bytes = Convert.FromBase64String(encrypted);
        var decrypted = decryptor.TransformFinalBlock(bytes, 0, bytes.Length);
        var json = Encoding.UTF8.GetString(decrypted);
        return JsonSerializer.Deserialize<T>(json)!;
    }
}
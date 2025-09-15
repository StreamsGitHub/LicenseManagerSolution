using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Shared;

public static class EncryptionHelper
{
    private static readonly byte[] Key = Encoding.UTF8.GetBytes("MySuperSecretKey1234567890123456"); // 32 bytes
    private static readonly byte[] IV = new byte[16] {
 0x00, 0x01, 0x02, 0x03,
 0x04, 0x05, 0x06, 0x07,
 0x08, 0x09, 0x0A, 0x0B,
 0x0C, 0x0D, 0x0E, 0x0F
 }; // 16 bytes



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
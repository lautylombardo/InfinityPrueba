using System.Security.Cryptography;
using System.Text;

namespace cfotech.InfinityWizard.Infrastructure.Helpers;

public static class CryptoHelper
{
    private static readonly string SecretKey = "<sacalo-de-SecretsManager>";

    public static string Encrypt(string plainText)
    {
        using var aes = Aes.Create();
        aes.Key = Convert.FromBase64String(SecretKey);
        aes.GenerateIV();

        var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        return $"{Convert.ToBase64String(aes.IV)}:{Convert.ToBase64String(cipherBytes)}";
    }

    public static string Decrypt(string cipherText)
    {
        var parts = cipherText.Split(':');
        var iv = Convert.FromBase64String(parts[0]);
        var buffer = Convert.FromBase64String(parts[1]);

        using var aes = Aes.Create();
        aes.Key = Convert.FromBase64String(SecretKey);
        aes.IV = iv;

        var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        var decryptedBytes = decryptor.TransformFinalBlock(buffer, 0, buffer.Length);

        return Encoding.UTF8.GetString(decryptedBytes);
    }
}

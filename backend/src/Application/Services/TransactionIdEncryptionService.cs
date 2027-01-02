using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace Application.Services;

public class TransactionIdEncryptionService
{
    private readonly byte[] _key;

    public TransactionIdEncryptionService(IConfiguration configuration)
    {
        var secretKey = configuration["Encryption:Key"]
            ?? throw new InvalidOperationException(
                "Encryption Key is missing"
            );

        _key = Convert.FromBase64String(secretKey);

        if (_key.Length != 32)
            throw new InvalidOperationException(
                "Encryption key must be 32 bytes"
            );
    }

    public string Encrypt(long id)
    {
        var plaintext = Encoding.UTF8.GetBytes(
            id.ToString()
        );

        var nonce = RandomNumberGenerator.GetBytes(12);
        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[16];

        using var aes = new AesGcm(_key, 16);

        aes.Encrypt(nonce, plaintext, ciphertext, tag);

        var result = new byte[
            nonce.Length + tag.Length + ciphertext.Length
        ];

        Buffer.BlockCopy(nonce, 0, result, 0, nonce.Length);
        Buffer.BlockCopy(tag, 0, result, nonce.Length, tag.Length);
        Buffer.BlockCopy(
            ciphertext,
            0,
            result,
            nonce.Length + tag.Length,
            ciphertext.Length
        );

        return Convert.ToBase64String(result)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    public long Decrypt(string encryptedId)
    {
        var normalized = encryptedId
            .Replace("-", "+")
            .Replace("_", "/");

        normalized = normalized.PadRight(
            normalized.Length + (4 - normalized.Length % 4) % 4,
            '='
        );

        var data = Convert.FromBase64String(normalized);

        if (data.Length < 29)
            throw new CryptographicException("Invalid encrypted ID");

        var nonce = data[..12];
        var tag = data[12..28];
        var ciphertext = data[28..];

        var plaintext = new byte[ciphertext.Length];

        using var aes = new AesGcm(_key, 16);

        aes.Decrypt(nonce, ciphertext, tag, plaintext);

        if (!long.TryParse(
            Encoding.UTF8.GetString(plaintext),
            out var id
        ) || id <= 0)
        {
            throw new CryptographicException("Invalid transaction ID");
        }

        return id;
    }
}
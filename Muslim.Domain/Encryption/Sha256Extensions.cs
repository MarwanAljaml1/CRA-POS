
#nullable enable
using System.Security.Cryptography;
using System.Text;

namespace Muslim.Domain.Encryption;

public static class Sha256Extensions
{
    public static string Sha256Hash(this string? input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant(); // hex
    }

    public static bool Sha256Equals(this string? input, string? hexHash)
        => !string.IsNullOrWhiteSpace(hexHash) &&
           string.Equals(input.Sha256Hash(), hexHash, StringComparison.OrdinalIgnoreCase);
}

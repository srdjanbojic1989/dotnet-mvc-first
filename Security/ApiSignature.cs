using System.Security.Cryptography;
using System.Text;

namespace DotnetMvcFirst.Security;

public static class ApiSignature
{
    public static string CreatePayload(string method, string pathAndQuery, string timestamp)
    {
        return $"{method.ToUpperInvariant()}\n{pathAndQuery}\n{timestamp}";
    }

    public static string Compute(string secretKey, string payload)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secretKey);
        var payloadBytes = Encoding.UTF8.GetBytes(payload);
        var hash = HMACSHA256.HashData(keyBytes, payloadBytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public static bool Matches(string expected, string provided)
    {
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        var providedBytes = Encoding.UTF8.GetBytes(provided);

        return expectedBytes.Length == providedBytes.Length
            && CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes);
    }
}

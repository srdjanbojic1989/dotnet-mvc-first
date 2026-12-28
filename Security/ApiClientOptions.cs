namespace DotnetMvcFirst.Security;

public class ApiClientOptions
{
    public const string SectionName = "ApiClient";

    public string AppKey { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    public int TimestampToleranceSeconds { get; set; } = 300;
}

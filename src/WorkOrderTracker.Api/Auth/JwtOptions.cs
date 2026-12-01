namespace WorkOrderTracker.Api.Auth;

public class JwtOptions
{
    public const string Section = "Jwt";

    public string Issuer { get; set; } = "WorkOrderTracker";
    public string Audience { get; set; } = "WorkOrderTracker.Client";
    public string Key { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60;
}

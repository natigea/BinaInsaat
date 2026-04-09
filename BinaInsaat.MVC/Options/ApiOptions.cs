namespace BinaInsaat.MVC.Options;

public sealed class ApiOptions
{
    public const string SectionName = "Api";
    public string BaseUrl { get; set; } = "https://localhost:7014/";
    public string? AccessToken { get; set; }
}

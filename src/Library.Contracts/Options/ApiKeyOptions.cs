namespace Library.Contracts.Options;

public class ApiKeyOptions
{
    public string HeaderName { get; set; } = "X-Api-Key";
    public string Value { get; set; } = string.Empty;
}

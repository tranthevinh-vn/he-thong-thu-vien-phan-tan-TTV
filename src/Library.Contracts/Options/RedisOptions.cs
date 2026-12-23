namespace Library.Contracts.Options;

public class RedisOptions
{
    public bool Enabled { get; set; } = true;
    public string ConnectionString { get; set; } = "localhost:6379";
    public string InstanceName { get; set; } = "library:";
    public int ConnectTimeoutMs { get; set; } = 1000;
    public int CacheTtlSeconds { get; set; } = 60;
}

public class RateLimitOptions
{
    public bool Enabled { get; set; } = true;
    public int LoginPerMinute { get; set; } = 10;
    public int LoginPerIpPerMinute { get; set; } = 30;
    public int RegisterPerHour { get; set; } = 5;
    public int ChangePasswordPerMinute { get; set; } = 5;
}

public class EmailOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 1025;
    public string FromAddress { get; set; } = "no-reply@library.local";
    public string FromName { get; set; } = "Thư viện số PTUDPT";
    public bool EnableSsl { get; set; }
    public string? UserName { get; set; }
    public string? Password { get; set; }
}

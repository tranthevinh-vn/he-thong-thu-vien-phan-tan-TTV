namespace Library.IntegrationTests;

[AttributeUsage(AttributeTargets.Method)]
public sealed class IntegrationFactAttribute : FactAttribute
{
    public IntegrationFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("RUN_INTEGRATION_TESTS") != "1")
        {
            Skip = "Đặt RUN_INTEGRATION_TESTS=1 (Docker đang chạy) để chạy test tích hợp.";
        }
    }
}

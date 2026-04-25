using Microsoft.Extensions.Configuration;
using APIAutomationFramework.Config;

namespace APIAutomationFramework.Utilities
{
    public static class ConfigurationHelper
    {
        private static readonly Lazy<ApiSettings> Settings = new(() =>
        {
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            return config.GetSection("ApiSettings").Get<ApiSettings>()
                   ?? throw new InvalidOperationException("ApiSettings section is missing or invalid.");
        });

        public static ApiSettings GetSettings() => Settings.Value;
    }
}
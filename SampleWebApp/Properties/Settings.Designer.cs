using Microsoft.Extensions.Configuration;

namespace SampleWebApp.Properties
{
    internal sealed class Settings
    {
        private static Settings defaultInstance;
        private readonly IConfiguration _configuration;

        private Settings(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public static Settings Default
        {
            get { return defaultInstance; }
        }

        public static void Initialize(IConfiguration configuration)
        {
            defaultInstance = new Settings(configuration);
        }

        public string HostTypeString
        {
            get { return _configuration["AppSettings:HostTypeString"] ?? "LocalHost"; }
        }

        public string DatabaseLoginPrefix
        {
            get { return _configuration["AppSettings:DatabaseLoginPrefix"] ?? "jonsmith_"; }
        }
    }
}

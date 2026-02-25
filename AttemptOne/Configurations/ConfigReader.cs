using Microsoft.Extensions.Configuration;

namespace AttemptOne.Configurations
{
    internal class ConfigReader
    {
        internal static IConfiguration AppSettings { get; set; }

        static ConfigReader()
        {
            AppSettings = new ConfigurationBuilder()
                      .AddJsonFile("appsettings.json").Build();
        }
    }
}

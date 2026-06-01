using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Utlities.Configurations
{
    public class ConfigurationManager
    {
        private static IConfigurationRoot _config;

        static ConfigurationManager()
        {
            _config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("Configurations/appsettings.json")
                .Build();
        }

        public static string GetValue(string key)
        {
            return _config[key];
        }

    }
}

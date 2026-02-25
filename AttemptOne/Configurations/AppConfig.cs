using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttemptOne.Configurations
{
    internal class AppConfig
    {
        internal static string Url = ConfigReader.AppSettings["Url"];
        internal static string Browser = ConfigReader.AppSettings["Browser"];
        internal static string VerifyUrl = ConfigReader.AppSettings["https://automationexercise.com/api/verifyLogin"];
    }
}

using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;

namespace AttemptOne.Helpers
{
    public class BrowserHelper
    {
        [ThreadStatic]
        private static IWebDriver driver;

        public IWebDriver InitBrowser(string browserName)
        {
            switch (browserName)
            {
                case "Firefox":

                    break;

                case "IE":

                    break;

                case "Chrome":
                    var options = new ChromeOptions();
                    //options.AddArgument("--headless");
                    driver = new ChromeDriver(options);
                    driver.Manage().Window.Maximize();
                    break;
            }
            return driver;
        }

        public static void CloseAllDrivers()
        {
            if (driver != null)
            {
                driver.Quit();
                driver = null;

            }

        }
    }
}

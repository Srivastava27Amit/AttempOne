using AttemptOne.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttemptOne.Pages
{
    public class BasePage
    {
        protected IWebDriver Driver;
        private BrowserHelper browserHelper;

        public BasePage()
        {
            browserHelper = new BrowserHelper();
            Driver = browserHelper.InitBrowser("Chrome");

        }

        //public void OpenBrowser()
        //{
        //    //BrowserHelper.InitBrowser("Chrome");
        //   // BrowserHelper.LoadApplication("https://google.com");
        //}

        public void NavigateToURL(string url)
        {
            Driver.Navigate().GoToUrl(url);
        }

        //public void CloseBrowser()
        //{

        //   // browserHelper.CloseAllDrivers();
        //}
    }
}

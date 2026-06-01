using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Text;

namespace Utlities.Drivers
{
    public class ChromeBrowser : IBrowser
    {
        public IWebDriver CreateDriver()
        {
            ChromeOptions options = new ChromeOptions();

            options.AddArgument("--start-maximized");
            return new ChromeDriver(options);
        }
    }
}

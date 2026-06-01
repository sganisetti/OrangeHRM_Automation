using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using System;
using System.Collections.Generic;
using System.Text;

namespace Utlities.Drivers
{
    public class EdgeBrowser : IBrowser
    {
        public IWebDriver CreateDriver()
        {
            EdgeOptions options = new EdgeOptions();
            
            return new EdgeDriver(options);
        }
    }
}

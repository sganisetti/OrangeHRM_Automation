using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace Utlities.Drivers
{
    internal interface IBrowser
    {
        public IWebDriver CreateDriver();
    }
}

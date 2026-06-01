using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace Utlities.Drivers
{
    public  class DriverFactory
    {
        public static IWebDriver GetDriver(string browsername)
        {
            IBrowser browser = browsername.ToLower() switch {
                

                "chrome" => new ChromeBrowser(),

                "edge" => new EdgeBrowser(),

                _ => throw new ArgumentException(
                 "Invalid Browser"
             )
              

            };
            return browser.CreateDriver();


        }


    }
}

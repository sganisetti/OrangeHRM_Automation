using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Utlities.helpers
{
    public class BasePage
    {
        IWebDriver _driver;
        WebDriverWait _wait;
        public BasePage(IWebDriver driver)
        {
            this._driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        public void Click(By by)
        {
            IWebElement element = _wait.Until(driver =>
            {
                IWebElement ele = driver.FindElement(by);

                return ele.Displayed && ele.Enabled ? ele : null;

            });
            element.Click();
        }


        public void EnterText(By by,string text)
        {
            IWebElement element = _wait.Until(driver =>
            {
                IWebElement ele = driver.FindElement(by);
                return ele.Displayed && ele.Enabled ? ele : null;
            });
            element.Clear();
            element.SendKeys(text);
        }
    }
}

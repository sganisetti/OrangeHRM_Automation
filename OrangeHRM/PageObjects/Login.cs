using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;
using Utlities.helpers;

namespace OrangeHRM_POM.PageObjects
{
    public class Login : BasePage
    {
        IWebDriver _driver;
        public Login(IWebDriver driver) : base(driver)
        {
            this._driver = driver;
        }

        private By userName = By.Name("username");
        private By password = By.Name("password");
        private By LoginBtn = By.XPath("//button[contains(@class,'oxd-button')]");



        public void EnterUserName(string user_Name)
        {
            EnterText(userName, user_Name);
        }

        public void EnterPassword(string passWord)
        {
            EnterText(password, passWord);
        }

        public void ClickOnLoginBtn()
        {
            Click(LoginBtn);
        }


    }
}

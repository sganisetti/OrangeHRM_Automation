using OpenQA.Selenium;
using OrangeHRM_POM.PageObjects;
using Reqnroll;
using System;
using Utlities.Configurations;

namespace TestLayer.StepDefinations
{
    [Binding]
    public class HRMNavigationsStepDefinitions
    {
        Login _login;
        private readonly IWebDriver _driver;
        public HRMNavigationsStepDefinitions(Login login, ScenarioContext scenarioContext)
        {
            _driver =
             scenarioContext.Get<IWebDriver>();
            _login = login;
        }
        [Given("user launches the browser and he is on loginpage")]
        public void GivenUserLaunchesTheBrowserAndHeIsOnLoginpage()
        {
            Console.WriteLine("launchd browser");
        }

        [When("user enters username")]
        public void WhenUserEntersUsername()
        {
            string username = ConfigurationManager.GetValue("userName");
            _login.EnterUserName(username);
        }

        [When("user enters password")]
        public void WhenUserEntersPassword()
        {
            string password = ConfigurationManager.GetValue("password");
            _login.EnterPassword(password);
        }

        [Then("user validates homepage")]
        public void ThenUserValidatesHomepage()
        {
           _login.ClickOnLoginBtn();
        }

    }
}

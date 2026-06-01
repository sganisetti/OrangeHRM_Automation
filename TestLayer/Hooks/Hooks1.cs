
using OpenQA.Selenium;
using OrangeHRM_POM.PageObjects;
using Reqnroll;
using Reqnroll.BoDi;
using Utlities.Configurations;
using Utlities.Drivers;

namespace TestLayer.Hooks
{
    [Binding]
    public sealed class Hooks1
    {
        //public static IWebDriver driver;

        private readonly ScenarioContext _scenarioContext;
        private readonly IObjectContainer _objectContainer;

        public Hooks1(ScenarioContext scenarioContext, IObjectContainer objectContainer)
        {
            _scenarioContext = scenarioContext;
            _objectContainer = objectContainer;
        }

        [BeforeScenario()]
        public void BeforeScenario()
        {

            string browser = ConfigurationManager.GetValue("browser");

            IWebDriver driver = DriverFactory.GetDriver(browser);



            string url  = ConfigurationManager.GetValue("url");

            driver.Navigate().GoToUrl(url);

            _scenarioContext.Set<IWebDriver>(driver);

            Login login = new Login(driver);

            _objectContainer.RegisterInstanceAs<Login>(login);
        }

       

        [AfterScenario]
        public void AfterScenario()
        {
           
        }
    }
}
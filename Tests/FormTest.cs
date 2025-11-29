using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumTests.Pages;

namespace SeleniumTests.Tests
{
    public class FormTest
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");
        }

        [Test]
        public void FillFormTest()
        {
            var form = new FormPage(driver);

            form.EnterFirstName("Aditya");
            form.EnterEmail("test@mail.com");
            form.SelectMale();
        }


        [TearDown]
        public void Cleanup()
        {
            driver.Quit();
        }
    }
}

using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace SeleniumTests.Pages
{
    public class FormPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

// Constructor
        public FormPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }
        private IWebElement FirstNameInput =>
            wait.Until(ExpectedConditions.ElementExists(
                By.XPath("//label[text()='First Name']/following::input[1]")));

        private IWebElement EmailInput =>
            wait.Until(ExpectedConditions.ElementExists(
                By.XPath("//input[contains(@placeholder,'Email')]")));

        private IWebElement MaleRadio =>
            wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("//input[@type='radio' and contains(@value,'Male')]")));

        public void EnterFirstName(string name)
        {
            FirstNameInput.Clear();
            FirstNameInput.SendKeys(name);
        }

        public void EnterEmail(string email)
        {
            EmailInput.Clear();
            EmailInput.SendKeys(email);
        }

        public void SelectMale()
        {
            if (!MaleRadio.Selected)
                MaleRadio.Click();
        }
    }
}

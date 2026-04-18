using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;
using System;

namespace SeleniumWebFormTests
{
    [TestFixture]
    public class WebFormTests
    {
        private IWebDriver _driver;
        private const string BaseUrl = "https://www.selenium.dev/selenium/web/web-form.html";
        private WebDriverWait _wait;

        [SetUp]
        public void SetUp()
        {
            var options = new ChromeOptions();
            // options.AddArgument("--headless");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--window-size=1280,800");

            _driver = new ChromeDriver(options);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            _driver.Navigate().GoToUrl(BaseUrl);
        }

        [TearDown]
        public void TearDown()
        {
            _driver?.Quit();
            _driver?.Dispose();
        }

        [Test]
        [Description("Сценарій 1: Введення тексту у текстове поле та пароль — перевірка значень")]
        public void Scenario1_TextAndPasswordInput_ValuesAreCorrect()
        {
            string expectedText = "Selenium Test";
            string expectedPassword = "SecurePass123";

            IWebElement textInput = _driver.FindElement(By.Name("my-text"));
            textInput.Clear();
            textInput.SendKeys(expectedText);

            IWebElement passwordInput = _driver.FindElement(By.Name("my-password"));
            passwordInput.Clear();
            passwordInput.SendKeys(expectedPassword);

            string actualText = textInput.GetAttribute("value");
            string actualPassword = passwordInput.GetAttribute("value");

            Assert.That(actualText, Is.EqualTo(expectedText), "Текстове поле повинно містити введений текст");
            Assert.That(actualPassword, Is.EqualTo(expectedPassword), "Поле пароля повинно містити введений пароль");

        }

        
        [Test]
        [Description("Сценарій 2: Вибір у випадаючому списку та зміна слайдера")]
        public void Scenario2_DropdownAndRangeSlider_CorrectValuesSelected()
        {
            string expectedOption = "Two";
            string expectedRange = "7"; 

            IWebElement selectElement = _driver.FindElement(By.Name("my-select"));
            var select = new SelectElement(selectElement);
            select.SelectByText(expectedOption);

            IWebElement rangeInput = _driver.FindElement(By.Name("my-range"));
            rangeInput.Click();
            rangeInput.SendKeys(Keys.Home);
            for (int i = 0; i < 7; i++)
                rangeInput.SendKeys(Keys.ArrowRight);

            string actualOption = select.SelectedOption.Text;
            string actualRange = rangeInput.GetAttribute("value");

            Assert.That(actualOption, Is.EqualTo(expectedOption), "Dropdown повинен мати обраний варіант 'Two'");
            Assert.That(actualRange, Is.EqualTo(expectedRange), $"Слайдер повинен мати значення {expectedRange}");

        }

       
        [Test]
        [Description("Сценарій 3: Активація checkbox та radio, відправка форми — перевірка переходу")]
        public void Scenario3_CheckboxRadioAndSubmit_NavigatesToResultPage()
        {
            IWebElement checkbox = _driver.FindElement(By.Id("my-check-1"));
            if (!checkbox.Selected)
                checkbox.Click();

            IWebElement radio = _driver.FindElement(By.Id("my-radio-2"));
            radio.Click();

            IWebElement textInput = _driver.FindElement(By.Name("my-text"));
            textInput.SendKeys("Test Submission");

            IWebElement submitButton = _driver.FindElement(By.CssSelector("button[type='submit']"));
            submitButton.Click();

            _wait.Until(d => d.Url.Contains("submitted"));

            string currentUrl = _driver.Url;
            string pageSource = _driver.PageSource;

            Assert.That(currentUrl, Does.Contain("submitted"),
                "URL після відправки повинен містити 'submitted'");

            Assert.That(pageSource, Does.Contain("Received!"),
                "Сторінка результату повинна відображати 'Received!'");

            Assert.That(currentUrl, Does.Contain("my-text=Test+Submission"),
                "URL повинен містити введений текст");

            Assert.That(currentUrl, Does.Contain("my-check=on"),
                "URL повинен підтверджувати що checkbox був активний");

            Assert.That(currentUrl, Does.Contain("my-radio=on"),
                "URL повинен підтверджувати що radio був вибраний");

        }
    }
}
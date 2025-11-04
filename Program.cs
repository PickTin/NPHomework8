using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        using IWebDriver driver = new EdgeDriver();

        try
        {
            driver.Manage().Window.Maximize();

            var url = "https://flagman.ua/spininhovi-vudylyshcha/c201224";
            driver.Navigate().GoToUrl(url);

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));

            Console.WriteLine("Page loaded: " + driver.Title);

      
            string[] articles = { "SS76ML", "SS77ML" };

            foreach (var article in articles)
            {
                var searchInput = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input[placeholder='Пошук товарів']")));
                searchInput.Clear();
                searchInput.SendKeys(article);

                var searchButton = driver.FindElement(By.CssSelector("button.header-search-btn"));
                searchButton.Click();

                var addToCartButton = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("button.price-btn-catalog")));
                addToCartButton.Click();

                Console.WriteLine($"Added to cart: {article}");
                Thread.Sleep(1000); 
            }

    
            driver.Navigate().GoToUrl("https://flagman.ua/checkout");
            Console.WriteLine("Checkout page loaded");

      
            var lastNameInput = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input[placeholder='Прізвище']")));
            lastNameInput.SendKeys("Іванов");

            var firstNameInput = driver.FindElement(By.CssSelector("input[placeholder='Ім’я']"));
            firstNameInput.SendKeys("Іван");

            var phoneInput = driver.FindElement(By.CssSelector("input[placeholder='+38 099 123 45 67']"));
            string phone = "0954291667";
            foreach (var ch in phone)
            {
                phoneInput.SendKeys(ch.ToString());
                Thread.Sleep(100); 
            }

            var emailInput = driver.FindElement(By.CssSelector("input[placeholder='Електронна пошта']"));
            emailInput.SendKeys("ivanov@example.com");

            var addressInput = driver.FindElement(By.CssSelector("input[placeholder='Адреса']"));
            addressInput.SendKeys("вул. Центральна, 1");

            Console.WriteLine("Form filled. Press Enter to close browser...");
            Console.ReadLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            driver.Quit();
        }
    }
}

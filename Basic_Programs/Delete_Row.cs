using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestSharpBasics.Basic_Programs
{
    public class DeleteRowExample
    {
        public static void Main(string[] args)
        {
            IWebDriver driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://www.techlistic.com/p/demo-selenium-practice.html");
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(30);

            // 1 Get all first-column values (Company names) into a list
            var elements = driver.FindElements(By.XPath("//table[@id='customers']//tr/td[1]"));
            List<string> companies = elements.Select(e => e.Text).ToList();

            Console.WriteLine("Original list:");
            companies.ForEach(c => Console.WriteLine(c));

            // 2 Remove one company from the list
            string targetCompany = "Island Trading";
            companies.Remove(targetCompany);

            Console.WriteLine("\nAfter deletion:");
            companies.ForEach(c => Console.WriteLine(c));

            driver.Quit();
        }
    }
}

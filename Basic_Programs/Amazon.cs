using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace RestSharpBasics.Basic_Programs
{
    public class Amazon
    {
        public static void Main(string[] args)
        {
            IWebDriver driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            // Navigate to Amazon
            driver.Navigate().GoToUrl("https://www.amazon.in");

            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            // Search for mobiles
            driver.FindElement(By.Id("twotabsearchtextbox")).SendKeys("mobiles" + Keys.Enter);

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Dynamic brand name (you can change this to any brand)
            string brandName = "Samsung";

            //  Dynamic XPath for checkbox by brand name
            string dynamicXPath = $"(//span[text()='{brandName}']/ancestor::div[@id='brandsRefinements']//i)[1]";

            Console.WriteLine($"Dynamic XPath for {brandName} checkbox: {dynamicXPath}");
            driver.FindElement(By.XPath(dynamicXPath)).Click();
            Console.WriteLine($"Clicked {brandName} checkbox!");

            // Wait to observe results
            Thread.Sleep(5000);

            driver.Quit();
        }
    }
}

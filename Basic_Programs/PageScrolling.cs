using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace RestSharpBasics.Basic_Programs;

public class PageScrolling
{
    public static void Main()
    {

        IWebDriver driver = new ChromeDriver();
        driver.Manage().Window.Maximize();

        // Step 2: Navigate to Amazon homepage
        driver.Navigate().GoToUrl("https://www.amazon.in/");

        // Step 3: Wait for page to load
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        
        wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));

        // Step 4: Scroll down by 1000 pixels
        IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
        js.ExecuteScript("window.scrollBy(0, 1000);");
        Console.WriteLine("Scrolled down 1000 pixels");

        // Step 5: Scroll to a specific element (e.g., footer)
        IWebElement footer = driver.FindElement(By.Id("navFooter"));
        js.ExecuteScript("arguments[0].scrollIntoView(true);", footer);
        Console.WriteLine("Scrolled to footer element");

        // Step 6: Scroll to bottom of page
        js.ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
        Console.WriteLine("Scrolled to bottom of page");

        // Step 7: Close the browser
        driver.Quit();
    }
}
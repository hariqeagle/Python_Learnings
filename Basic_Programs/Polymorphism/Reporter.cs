namespace RestSharpBasics.Basic_Programs.Polymorphism;


public class Reporter
{
    public virtual void reportStep(string description, string status)
    {
        Console.WriteLine($"Description: {description}");
        Console.WriteLine($"Status: {status}");

    }

    public virtual void reportStep(string description, string status, bool snap)
    {
        Console.WriteLine($"Description: {description}");
        Console.WriteLine($"Status: {status}");
        Console.WriteLine("SnapShot Taken");

    }


    public static void Main(string[] args)
    {
        Reporter rep = new Reporter();
        rep.reportStep("Login to the application", "Pass");
        rep.reportStep("Enter the username", "Pass", true);
    }
}

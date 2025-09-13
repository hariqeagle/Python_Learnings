namespace RestSharpBasics.Basic_Programs.Polymorphism;

// Derived class
public class ExtendReport : Reporter
 {
    public override void reportStep(string description, string status)
    {
        Console.WriteLine($"[ExtendReport] Description: {description}");
        Console.WriteLine($"[ExtendReport] Status: {status}");
        Console.WriteLine("SnapShot not Taken");
        Console.WriteLine("I'm from ExtendReport class");

    }

    public static void Main(string[] args)
    {
        ExtendReport ext = new ExtendReport();
        ext.reportStep("Login to the application", "Pass");
    }
}

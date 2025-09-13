namespace RestSharpBasics.Basic_Programs;

public class Highest_Array
{

    public static void Main(string[] args)
    {
        int[] numbers = { 12, 45, 7, 89, 34, 23 };

        var sorted = numbers.OrderByDescending(n => n).ToArray();

   
        int thirdHighest = sorted[2];

        Console.WriteLine("3rd Highest number is: " + thirdHighest);

    }
}

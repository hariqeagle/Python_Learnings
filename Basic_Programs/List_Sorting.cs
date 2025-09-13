namespace RestSharpBasics.Basic_Programs;

public class List_Sorting
{
    public static void Main(string[] args)
    {

        // Step 1: Create a list of strings
        List<string> names = new List<string> { "Amazon", "Flipkart", "Meesho", "eBay" };

        // Step 2: Sort the list based on the length of each string

        // (names.Sort(...) → rearranges the items in the list.
        names.Sort((first, second) => first.Length.CompareTo(second.Length));
        // Step 3: Print the sorted list
        foreach (string name in names)
        {
            Console.WriteLine(name);
        }
    }

}
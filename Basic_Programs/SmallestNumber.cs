namespace RestSharpBasics.Basic_Programs;

public class SmallestNumber
{
    public static void Main(string[] args)
    {
        int[] numbers = { 45, 12, 67, 23, 5, 19 };

        Array.Sort(numbers); // Now numbers = {5, 12, 19, 23, 45, 67}

        // Step 2: Get the 3rd smallest (index 2)
        int thirdSmallest = numbers[2];

        // Step 3: Print the result
        Console.WriteLine("3rd smallest number: " + thirdSmallest);


        //Alternative approach without sorting

        // int[] nums = { 45, 12, 67, 23, 5, 19 };
        // int first, second, third;

        // first = second = third = int.MaxValue;

        // foreach (int num in nums)
        // {
        //     if (num < first)
        //     {
        //         third = second;
        //         second = first;
        //         first = num;
        //     }
        //     else if (num < second && num != first)
        //     {
        //         third = second;
        //         second = num;
        //     }
        //     else if (num < third && num != second && num != first)
        //     {
        //         third = num;
        //     }
        // }

        // Console.WriteLine("3rd smallest number: " + third);





    }
}

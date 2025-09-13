namespace RestSharpBasics.Basic_Programs;


    class Number_Sequence
    {

        public static void Main(string[] args)
        {
            int n = 100;//input number

            int total = n * 2; // total iterations (forward + backward) 200

            for (int i = 1; i <= total; i++)
            {
                if (i <= n)
                {
                    Console.WriteLine(i); // Forward sequence
                }
                else
                {
                    Console.WriteLine((total - i + 1)); // Backward sequence 
                }

            }

        }
    }

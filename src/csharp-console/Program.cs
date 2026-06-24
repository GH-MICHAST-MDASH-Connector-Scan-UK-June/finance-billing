using System;

namespace finance_billing
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("finance-billing - Console Application");
            ProcessData();
        }

        static void ProcessData()
        {
            // Sample processing logic
            string input = Console.ReadLine();
            if (input != null)
            {
                Console.WriteLine(input.ToUpper());
            }
        }
    }
}

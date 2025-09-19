// See https://aka.ms/new-console-template for more information
using System;

namespace SystemTime
{
    class program
    {
        static void Main(string[] args)
        {
            long    usdValue;
            while (true)
            {
                Console.Write("Enter USD: ");
                string  value = Console.ReadLine();
                if (long.TryParse(value, out usdValue))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input! Please enter a string value.");
                }
            }
            long VND= usdValue * 23000;
            Console.WriteLine(usdValue+" USD = " + VND+ " VNĐ");
        }
    }

}
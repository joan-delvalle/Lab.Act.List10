using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> inputNumbers = new List<int>();
                List<int> evenList = new List<int>();
                List<int> oddList = new List<int>();

                Console.WriteLine("Enter 12 numbers:");

                while (inputNumbers.Count < 12)
                {
                    Console.Write($"Number {inputNumbers.Count + 1}: ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int num))
                    {
                        inputNumbers.Add(num);

                        if (num % 2 == 0)
                            evenList.Add(num);
                        else
                            oddList.Add(num);
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a whole number.");
                    }
                }

                Console.WriteLine("\n Original Numbers");
                Console.WriteLine(string.Join(", ", inputNumbers));

                Console.WriteLine("\n Even Numbers");
                Console.WriteLine(string.Join(", ", evenList));

                Console.WriteLine("\n Odd Numbers");
                Console.WriteLine(string.Join(", ", oddList));
            
        }

    }
}


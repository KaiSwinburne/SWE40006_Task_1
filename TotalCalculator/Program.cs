using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DLLAddition;
using DLLSubtraction;
using DLLMultiplication;

namespace TotalCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Hello, You can start your calculation now.\n");
                Console.WriteLine("Choose the function: " +
                    "\n1. Press 1 for addition" +
                    "\n2. Press 2 for subtraction" +
                    "\n3. Press 3 for multiplication");
                int selectFunc = int.Parse(Console.ReadLine());

                //check if input is correct
                if (selectFunc == 1 || selectFunc == 2 || selectFunc == 3)
                {
                    Console.Write("\nEnter first value: ");
                    int val1 = int.Parse(Console.ReadLine());

                    Console.Write("Enter second value: ");
                    int val2 = int.Parse(Console.ReadLine());

                    int total = 0;

                    switch (selectFunc)
                    {
                        case 1:
                            total = Addition.Add(val1, val2);
                            break;
                        case 2:
                            total = Subtraction.Sub(val1, val2);
                            break;
                        case 3:
                            total = Multiplication.Multiply(val1, val2);
                            break;
                        default:
                            break;
                    }
                    Console.WriteLine($"\nYour total is: {total}");

                    Console.Write("\nPress \"e\" to exit, Press \"r\" to restart: ");
                    string choice = Console.ReadLine().ToLower();

                    //check for user's choice
                    if (choice == "e")
                    {
                        break;
                    }
                    else if (choice == "r")
                    {
                        Console.Clear();
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input, Exiting...");
                        break;
                    }
                }

                else
                {
                    break;
                }

                
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Xml.Serialization;
//Write a Math Calc Program that allows Users to enter the values and operation and the Program
//should display the result based on
//the operator the user has typed. It should be in a loop until the user specifies to close it.
namespace SampleConApp
{
    internal class Assignment3
    {
        static void Main(string[] args)
        {
            string choice = "y";

            Console.WriteLine("Welcome to the Math Calculator");

            while (choice.ToLower() == "y")
            {
                Console.WriteLine("Enter Operator 1");
                int n1 = Console.Read();
                Console.WriteLine("Enter Operator 2");
                int n2 = Console.Read();
                Console.WriteLine("\"Enter Operator (+, -, *, /, %)\"");
                string op = Console.ReadLine();
                double r;

                switch (op)
                {
                    case "+":
                        r = n1 + n2;
                        Console.WriteLine("Result: " + r);
                        break;
                    case "-":
                        r = n1 - n2;
                        Console.WriteLine("Result: " + r);
                        break;
                    case "*":
                        r = n1 * n2;
                        Console.WriteLine("Result: " + r);
                        break;
                    case "/":
                        r = n2 != 0 ? (double)n1 / n2 : double.NaN;
                        Console.WriteLine("Result: " + r);
                        break;
                    case "%":
                        r = n2 != 0 ? n1 % n2 : double.NaN;
                        Console.WriteLine("Result: " + r);
                        break;
                    default:
                        Console.WriteLine("Invalid Operator");
                        break;
                }
                Console.WriteLine("Do you want to continue (y/n)?");
                choice = Console.ReadLine();
            }
        }
    }
}
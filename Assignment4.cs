using System;

namespace SampleConApp
{
    internal class Assignment4
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the type of array elements (int, double, string):");
            string typeInput = Console.ReadLine().ToLower();

            Console.WriteLine("Enter the size of the array:");
            int size = Convert.ToInt32(Console.ReadLine());

            if (typeInput == "int")
            {
                int[] arr = new int[size];
                for (int i = 0; i < size; i++)
                {
                    Console.Write($"Enter value for element {i}: ");
                    arr[i] = Convert.ToInt32(Console.ReadLine());
                }
                Console.WriteLine("Array contents:");
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.WriteLine($"Element {i}: {arr[i]}");
                }
            }
            else if (typeInput == "double")
            {
                double[] arr = new double[size];
                for (int i = 0; i < size; i++)
                {
                    Console.Write($"Enter value for element {i}: ");
                    arr[i] = Convert.ToDouble(Console.ReadLine());
                }
                Console.WriteLine("Array contents:");
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.WriteLine($"Element {i}: {arr[i]}");
                }
            }
            else if (typeInput == "string")
            {
                string[] arr = new string[size];
                for (int i = 0; i < size; i++)
                {
                    Console.Write($"Enter value for element {i}: ");
                    arr[i] = Console.ReadLine();
                }
                Console.WriteLine("Array contents:");
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.WriteLine($"Element {i}: {arr[i]}");
                }
            }
            else
            {
                Console.WriteLine("Invalid type specified.");
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleConApp
{
    internal class Assignment1
    {
        public static void Main(string[] args)
        {

            Console.WriteLine($"The range of INT is from {int.MinValue} to {int.MaxValue} ");
            Console.WriteLine($"The range of LONG is from {long.MinValue} to {long.MaxValue}");
            Console.WriteLine($"The range of SHORT is from {short.MinValue} to {short.MaxValue}");
            Console.WriteLine($"The range of BYTE is from {byte.MinValue} to {byte.MaxValue}");
            Console.WriteLine($"The range of FLOAT is from {float.MinValue} to {float.MaxValue}");
            Console.WriteLine($"The range of DOUBLE is from {double.MinValue} to {double.MaxValue}");
            Console.WriteLine($"The range of DECIMAL is from {decimal.MinValue} to {decimal.MaxValue}");
            Console.WriteLine($"The range of CHAR is from {char.MinValue} to {char.MaxValue}");
            Console.WriteLine($"The range of SBYTE is from {sbyte.MinValue} to {sbyte.MaxValue}");
        }
    }
}

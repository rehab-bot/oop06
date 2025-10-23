using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop06.project02
{
    internal static class Maths
    {
        public static int Add(int x, int y)
        {
            return x + y;
        }
        public static int Subtract(int x, int y)
        {
            return x - y;
        }
        public static int Multiply(int x, int y)
        {
            return x * y;
        }
        public static double Divide(int x, int y)
        {
            if (y == 0)
            {
                throw new DivideByZeroException("Denominator cannot be zero.");
            }
            return (double)x / y;
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NestedIfExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int value1 = 7, value2 = -23, value3 = 13;
            if (value1 > value2)//first condition
            {
                if (value1 > value3)//second condition
                {
                    Console.WriteLine("largest is" + value1);
                }
                else
                {
                    Console.WriteLine("largest is" + value3);
                }
            }
            else
            {
                if (value2 > value3)
                {
                    Console.WriteLine("largest is" + value2);
                }
                else
                {
                    Console.WriteLine("largest is" + value3);
                }
            }

        }
    }
}

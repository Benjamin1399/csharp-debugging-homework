using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleUI
{
    class Program
    {
        static void Main(string[] args)
        {
            // In order to prevent infinite loop, i needs to start from 1 
            for (int i = 1; i < 10; i*=5)
            {
                Console.WriteLine($"The value of i is {i}");
            }
        }
    }
}

using System;

namespace CSharp_Interview_Question
{
    class Program
    {
        static void Main(string[] args)
        {
          int a = 10;
          int b = 20;
            Console.WriteLine($"Before Swap: a = {a}, b = {b}");
            Console.WriteLine("------------------------------");
            // Swap values without using a temporary variable
            a = a + b; //30
            b = a - b; //10
            a = a - b; //20

        }
    }
}

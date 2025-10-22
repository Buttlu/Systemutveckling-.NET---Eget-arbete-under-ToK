using System;

namespace lvAble
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ReadLine();
            string? s = Console.ReadLine();
            
            if (s.Contains("lv")) {
                Console.WriteLine(0);
                return;
            } else if (s.Contains("l") || s.Contains("v")) {
                Console.WriteLine(1); 
                return;
            }
            Console.WriteLine(2);
        }
    }
}
using System;
using System.Collections.Generic;

namespace AEqualsB
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            int n = int.Parse(Console.ReadLine());
            string[][] instructions = new string[n][];
            for (int i = 0; i < n; i++) {
                instructions[i] = Console.ReadLine().Split("=");
            }

            int iteration = 0;
            int instruction = 0;
            while (true) {
                if (iteration >= 5000) {
                    Console.WriteLine("Time Limit Exceeded");
                    break;
                }

                string? tempStr = ApplyRule(s, instructions);
                if (tempStr is null) {
                    Console.WriteLine(s);
                    break;
                }

                if (tempStr.Length > 255) {
                    Console.WriteLine("Memory Limit Exceeded");
                    break;
                }

                s = tempStr;
                iteration++;
                instruction = (instruction + 1) % n;
            }
        }

        private static string? ApplyRule(string s, string[][] instructions) {
            foreach (var instruction in instructions) {
                int index = s.IndexOf(instruction[0]);
                if (index == -1) continue;
                s = s.Remove(index, instruction[0].Length);
                s = s.Insert(index, instruction[1]);
                return s;
            }
            return null;
        }
    }
}
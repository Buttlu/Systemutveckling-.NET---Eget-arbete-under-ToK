namespace ForIteration
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 10; i++) {
                //Console.WriteLine(i);
                if (i == 7) {
                    Console.WriteLine("Found seven!");
                    break;
                }
            }

            for (int value = 0; value < 12; value++) {
                Console.WriteLine(value);
            }

            Console.ReadLine();
        }
    }
}

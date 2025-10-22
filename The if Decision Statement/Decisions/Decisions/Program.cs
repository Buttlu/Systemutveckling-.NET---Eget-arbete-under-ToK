namespace Decisions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Console.WriteLine("Big giveaway!");
            Console.Write("Choose a door: 1, 2, or 3: ");
            string? userValue = Console.ReadLine();

            string message = "You won a new ";
            if (userValue == "1")
                message += "car!";
            else if (userValue == "2")
                message += "boat!";
            else if (userValue == "3")
                message += "cat!";
            else {
                message = "Invalid input. ";
                message += "You lose";
            }
            
            Console.WriteLine(message);

            Console.ReadLine();*/

            Console.WriteLine("Big giveaway!");
            Console.Write("Choose a door: 1, 2, or 3: ");
            string? userValue = Console.ReadLine();

            string message = userValue == "1" ? "boat" : "strand of lint";
            Console.WriteLine("You entered {0}, therefore you won a {1}", userValue, message);
            //Console.WriteLine($"You won a {message}");
            Console.ReadLine();
        }
    }
}

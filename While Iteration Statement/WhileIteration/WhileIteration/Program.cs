namespace WhileIteration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool displayMenu = true;
            while (displayMenu) {
                displayMenu = MainMenu();
            }
            MainMenu();
        }

        private static bool MainMenu() {
            Console.Clear();
            Console.WriteLine("Choose an option: ");
            Console.WriteLine("1: Print numbers");
            Console.WriteLine("2: Guessing game");
            Console.WriteLine("3: Exit");
            string result = Console.ReadLine();
            if (result == "1") {
                PrintNumbers();
                return true;
            } else if (result == "2") {
                GuessingGame();
                return true;
            } else if (result == "3") {
                return false;
            } else {
                return true;
            }
        }

        private static void PrintNumbers() {
            Console.Clear();
            Console.WriteLine("Print numbers");
            Console.Write("Type a nunber: ");
            int result = int.Parse(Console.ReadLine());
            int counter = 1;
            while (counter < result+1) {
                Console.Write($"{counter}-");
                counter++;
            }
        }

        private static void GuessingGame() {
            Console.Clear();
            Console.WriteLine("Guessing Game!");

            int guesses = 0;
            Random rand = new Random();
            int randomNumber = rand.Next(1, 11);
            bool incorrect = true;

            do {
                Console.Write("Guess a number between 1 and 10: ");
                int result = int.Parse(Console.ReadLine());

                if (result == randomNumber) {
                    incorrect = false;
                }

                Console.WriteLine("Wrong");
                guesses++;
            } while (incorrect);

            Console.WriteLine("Correct! It took you {0} guesses", guesses);
            Console.ReadLine();
        }
    }
}

namespace SimpleMethod
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Name Game");

            Console.Write("What's you first name? ");
            string firstName = Console.ReadLine();
            
            Console.Write("What's you last name? ");
            string lastName = Console.ReadLine();

            Console.Write("In what city were you born? ");
            string city = Console.ReadLine();
            
            Console.Write("Result: ");
            DisplayResult(ReverseString(firstName), ReverseString(lastName), ReverseString(city));
        }

        private static string ReverseString(string message) {
            char[] messageArray = message.ToCharArray();
            Array.Reverse(messageArray);
            return String.Concat(messageArray);
        }

        private static void DisplayResult(string reversedFirstName, string reversedLastName, string reversedCity) {
            Console.Write(String.Format("{0} {1} {2}",
                reversedFirstName,
                reversedLastName,
                reversedCity
            ));
        }

        private static void DisplayResult(string message) {
            Console.Write(message);
        }

        /*private static void HelloWorld() {
            Console.WriteLine("Hello world!");
        }*/
    }
}

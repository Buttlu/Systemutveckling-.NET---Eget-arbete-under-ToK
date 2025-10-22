namespace Variables;

class Program
{
    static void Main(string[] args)
    {
        /*int x;
        int y;

        x = 7;
        y = x + 3;
        Console.WriteLine(y);
        Console.ReadLine();*/

        Console.WriteLine("What is your name?");

        Console.Write("Type your first name: ");
        string? firstName = Console.ReadLine();

        Console.Write("Type your last name: ");
        string? lastName = Console.ReadLine();

        Console.WriteLine($"Hello, {firstName} {lastName}");
    }
}

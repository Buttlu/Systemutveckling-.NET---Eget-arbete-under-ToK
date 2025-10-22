using System.Text;

namespace Multiplication;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<int, int> sideLenthgs = new() {
            { 1, 9 },
            { 2, 13 },
            { 3, 17 },
            { 4, 21 }
        };

        string input = "";
        while (input != "0 0") {
            input = Console.ReadLine();
            string[] nums = input.Split(" ");
            int topNumber = int.Parse(nums[0]);
            int bottomNumber = int.Parse(nums[1]);
            string product = (topNumber * bottomNumber).ToString();
            int width = sideLenthgs[nums[0].Length];
            int height = sideLenthgs[nums[1].Length];

            PrintFullLine(width);
            PrintInline(nums[0].Length, width);
            CreateSquare(nums[0][0], nums[1][0], width, false, product[1], true);
            PrintInline(nums[0].Length, width);
            PrintFullLine(width);
            break;
        }
    }

    private static void PrintFullLine(int width) => 
        Console.WriteLine($"+{new String('-', width-2)}+");

    private static void PrintInline(int numLength, int width) => 
        Console.WriteLine($"| +{new StringBuilder(width).Insert(0, "---+", numLength)} |");
    
    private static void CreateSquare(
        int topNumber, 
        int rightDigit,
        int width,
        bool attaches,
        int? leftDigit,
        bool leftSlash
        ) {
        var products = new string[width];
        for (int i = 0; i < width; i++) {
            products[i] = (topNumber.ToString()[i] * rightDigit).ToString();
        }

        Console.WriteLine();
    }

    private static void DrawSquareLine(
        int row, // 1, 2, or 3
        int colNums, // number of columns <= 4
        int pNum,
        int? rightNum,
        int? leftNum,
        bool leftSlash
        ) {

    }
}

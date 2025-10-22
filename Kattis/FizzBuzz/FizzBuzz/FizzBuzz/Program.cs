namespace FizzBuzz
{
    internal class Program
    {
        static void Main(string[] args) {
            string? ints = Console.ReadLine();
            string[] nums = ints.Split(' ');
            int x = Convert.ToInt32(nums[0]);
            int y = Convert.ToInt32(nums[1]);
            int n = Convert.ToInt32(nums[2]);
            Dictionary<int, string> change = new() {
                { x, "Fizz" },
                { y, "Buzz" }
            };

            for (int i = 1; i <= n; i++) {
                string output = "";
                foreach (var (key, value) in change)
                    if (i % key == 0) output += value;                
 
                if (output == "") output = i.ToString();

                Console.WriteLine(output);
            }
        }
    }
}

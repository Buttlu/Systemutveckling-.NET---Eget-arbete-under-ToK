namespace DatesAndTimes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DateTime value = DateTime.Now;
            //Console.WriteLine(value.ToString());
            //Console.WriteLine(value.ToShortDateString());
            //Console.WriteLine(value.ToShortTimeString());
            //Console.WriteLine(value.ToLongDateString());
            //Console.WriteLine(value.ToLongTimeString());

            //Console.WriteLine(value.AddDays(3).ToLongDateString());
            //Console.WriteLine(value.AddHours(3).ToLongTimeString());
            //Console.WriteLine(value.AddDays(-3).ToLongDateString());

            //Console.WriteLine(value.Month);

            //DateTime birthday = new DateTime(2002, 1, 19);
            //Console.WriteLine(birthday.ToShortDateString());

            DateTime birthday = DateTime.Parse("1/19/2002");
            TimeSpan age = DateTime.Now.Subtract(birthday);
            Console.WriteLine(age.TotalDays);
        }
    }
}

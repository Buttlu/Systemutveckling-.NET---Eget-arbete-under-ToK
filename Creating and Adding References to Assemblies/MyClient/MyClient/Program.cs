using MyCodeLibrary;

namespace MyClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Scrape scrape = new();
            string value = scrape.ScrapeWebpage("https://msdn.microsoft.com");
            Console.WriteLine(value);
        }
    }
}
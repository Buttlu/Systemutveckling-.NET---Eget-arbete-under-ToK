using System.Net;
using System.Reflection.Metadata.Ecma335;

namespace ScrapeLibrary
{
    public class Scrape
    {
        public string ScrapeWebpage(string url) {
            return GetWebpage(url);
        }

        public string ScrapeWebpage(string url, string filepath) {
            string reply = GetWebpage(url);
            File.WriteAllText(filepath, reply);
            return reply;
        }

        private string GetWebpage(string url) {
            WebClient client = new();
            string content = client.DownloadString(url);
            content += "That's all";
            return content;
        }
    }
}

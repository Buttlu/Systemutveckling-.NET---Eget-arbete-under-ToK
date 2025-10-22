using System.Text;

namespace WorkingWIthStrings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string str = "My \"so-called\" life";
            //string str = "What if I need a \nnew line?";
            //string str = "Go to your C:\\ Drive";
            //string str = @"Go to your C:\ Drive";
            //string str = String.Format("{1} = {0}", "First", "Second");
            //string str = String.Format("{0:C}", 123.45);
            //string str = String.Format("{0:N}", 123456789);
            //string str = String.Format("{0:P}", .123);
            //string str = String.Format("Phone Number: {0:+## ## ### ## ##}", 12345678901);

            //string str = " That summer we took thress across the board  ";
            //str = str.Substring(6, 14);
            //str = str.ToUpper();
            //str = str.Replace(" ", "--");
            //str = str.Remove(6, 14);
            /*
            str = String.Format("Length before: {0}, Length after: {1}", 
                str.Length, 
                str.Trim().Length);
            */

            /*
            string str = "";
            for (int i = 0; i < 100; i++) {
                str += "--" + i.ToString();
            }
            */

            StringBuilder str = new StringBuilder();
            for (int i = 0; i < 100; i++) {
                str.Append("--" + i.ToString());
            }

            Console.WriteLine(str);
        }
    }
}

using Communication.Interfaces;
using System.Text;

namespace Communication.Services
{
    public class ConsoleCommunication : IConsoleCommunication
    {
        public ConsoleCommunication()
        {
            EnableUTF8Console();
        }

        public void SendText(string text = "")
        {
            Console.Write(text);
        }

        public void SendTextLine(string text = "")
        {
            Console.WriteLine(text);
        }

        public void SendTextColor(string text, ConsoleColor color)
        {
            var currentColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ForegroundColor = currentColor;
        }

        public void SendTextLineColor(string text, ConsoleColor color)
        {
            var currentColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ForegroundColor = currentColor;
        }

        private void EnableUTF8Console()
        {
            Console.OutputEncoding = Encoding.UTF8;
        }
    }
}

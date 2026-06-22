namespace Communication.Interfaces
{
    public interface IConsoleCommunication : ICommunication
    {
        void SendTextLine(string text);
        void SendTextColor(string text, ConsoleColor color);
        void SendTextLineColor(string text, ConsoleColor color);
    }
}

using LoginSecurityMonitor.Services;

namespace LoginSecurityMonitor
{
    internal class Program
    {
        static void Main(string[] args)
        { ConsoleMenu menu = new ConsoleMenu();
            menu.Run();
        }
    }
}
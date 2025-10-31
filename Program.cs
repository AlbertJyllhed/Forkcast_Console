namespace Forkcast_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (Menu.RunProgram())
            {
                Console.WriteLine("Press enter to return to menu.");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}

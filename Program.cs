namespace Forkcast_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool runProgram = true;

            while (runProgram)
            {
                Menu.DisplayMenu();
                runProgram = Menu.RunProgram();

                if (runProgram)
                {
                    Console.WriteLine("Press enter to return to menu.");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
    }
}

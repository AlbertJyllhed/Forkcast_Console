using System.Xml.Linq;

namespace Forkcast_Console
{
    internal static class Input
    {
        public static string GetString()
        {
            string? input = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Invalid input, try again.");
                input = Console.ReadLine();
            }

            input = input.Trim();
            input = char.ToUpper(input[0]) + input.Substring(1);

            return input;
        }

        public static int GetInt()
        {
            int input;

            while (!int.TryParse(Console.ReadLine(), out input))
            {
                Console.WriteLine("Invalid input, try again.");
            }

            return input;
        }

        public static int GetIndex<T>(List<T> list)
        {
            int index = GetInt();

            while(index > list.Count || index < 0)
            {
                Console.WriteLine("Invalid index, out of range.");
            }

            return index - 1;
        }

        public static bool GetBool() => GetString() == "Y";
    }
}

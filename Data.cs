using Newtonsoft.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Forkcast_Console
{
    internal static class Data
    {
        static string Path = "..\\..\\..\\Data.json";

        public static void Save(List<Recipe> recipes)
        {
            try
            {
                string output = JsonConvert.SerializeObject(recipes, Formatting.Indented);
                File.WriteAllText(Path, output);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public static List<Recipe>? Load()
        {
            List<Recipe>? data;

            try
            {
                string json = File.ReadAllText(Path);
                data = JsonConvert.DeserializeObject<List<Recipe>>(json);
            }
            catch
            {
                data = new List<Recipe>();
            }

            return data;
        }
    }
}

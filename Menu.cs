namespace Forkcast_Console
{
    internal class Menu
    {
        static List<Recipe> Recipes = Data.Load();

        public static void DisplayMenu()
        {
            Console.WriteLine("1. Create Recipe\n" +
                "2. Edit Recipe\n" +
                "3. Get Recipes of the Week\n" +
                "4. Remove Recipe\n" +
                "0. Exit");
        }

        public static bool RunProgram()
        {
            int choice = Input.GetInt();
            Console.Clear();

            switch (choice)
            {
                case 1:
                    CreateRecipe();
                    break;
                case 2:
                    EditRecipe();
                    break;
                case 3:
                    GetWeeklyRecipes();
                    break;
                case 4:
                    RemoveRecipe();
                    break;
                case 0:
                    return false;
                default:
                    Console.WriteLine("Invalid input.");
                    break;
            }

            Data.Save(Recipes);
            return true;
        }

        public static void CreateRecipe()
        {
            var recipe = Recipe.GetRecipe();
            Recipes.Add(recipe);
        }

        public static void EditRecipe()
        {
            if (Recipes.Count == 0) return;

            GetRecipes();

            Console.Write("Please enter a number to choose which recipe to edit: ");
            int index = Input.GetIndex(Recipes);

            Console.WriteLine($"Editing {Recipes[index].Title}.");
            Recipes[index] = Recipe.GetRecipe();
        }

        public static void GetRecipes()
        {
            if (Recipes.Count == 0) return;

            for (int i = 0; i < Recipes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Recipes[i].Title}");
            }
        }

        public static void GetWeeklyRecipes()
        {
            if (Recipes.Count == 0) return;

            var weeklyRecipes = new List<Recipe>();
            var random = new Random();

            for (int i = 0; i < 7; i++)
            {
                int index = random.Next(0, Recipes.Count);
                weeklyRecipes.Add(Recipes[index]);
                Console.WriteLine($"{i + 1}. {weeklyRecipes[i].Title}");
            }

            Console.Write("Do you want to inspect a recipe? (y/n)\n" +
                "Please enter your answer: ");
            bool inspect = Input.GetBool();

            if (inspect)
            {
                Console.Write("Please enter a number to inspect a recipe: ");
                int inspectIndex = Input.GetIndex(weeklyRecipes);

                weeklyRecipes[inspectIndex].PrintRecipe();
            }
        }

        public static void RemoveRecipe()
        {
            if (Recipes.Count == 0) return;

            GetRecipes();

            Console.Write("Please enter a number to choose which recipe to remove: ");
            int index = Input.GetIndex(Recipes);

            Console.WriteLine($"Removed {Recipes[index].Title} from the recipe list.");
            Recipes.RemoveAt(index);
        }
    }
}

namespace Forkcast_Console
{
    internal class Recipe
    {
        public string Title { get; set; } = "Recipe Title";
        public List<Ingredient> Ingredients { get; set; } = [];
        public string Instructions { get; set; } = "Recipe Instructions";

        public Recipe(string title, List<Ingredient> ingredients, string instructions)
        {
            Title = title;
            Ingredients = ingredients;
            Instructions = instructions;
        }

        public static Recipe GetRecipe()
        {
            Console.Write("Please enter the title of the recipe: ");
            string title = Input.GetString();

            var ingredients = GetIngredients();

            Console.Write("Please enter recipe instructions: ");
            string instructions = Input.GetString();

            return new Recipe(title, ingredients, instructions);
        }

        static List<Ingredient> GetIngredients()
        {
            var ingredients = new List<Ingredient>();

            Console.Write("Add your first ingredient: ");
            ingredients.Add(Ingredient.GetIngredient());

            bool answer = true;
            while (answer)
            {
                Console.Write("Do you want to add another ingredient? (y/n)\n" +
                "Please enter your answer: ");
                answer = Input.GetBool();
                if (answer)
                {
                    ingredients.Add(Ingredient.GetIngredient());
                }
            }

            return ingredients;
        }

        public void PrintRecipe()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(Title);
            Console.ResetColor();

            foreach (Ingredient ingredient in Ingredients)
            {
                Console.WriteLine($"* {ingredient.Name}");
            }
            Console.WriteLine();

            Console.WriteLine(Instructions);
        }
    }
}

namespace Forkcast_Console
{
    internal class Recipe
    {
        static List<string> _categories = ["Meat", "Chicken", "Fish", "Soup", "Vegetarian", "Vegan"];

        public string Title { get; set; } = "Recipe Title";
        public List<string> Categories { get; set; } = [];
        public List<Ingredient> Ingredients { get; set; } = [];
        public string Instructions { get; set; } = "Recipe Instructions";

        public Recipe(string title, List<Ingredient> ingredients, string instructions, List<string> categories)
        {
            Title = title;
            Ingredients = ingredients;
            Instructions = instructions;
            Categories = categories;
        }

        public static Recipe GetRecipe()
        {
            Console.Write("Please enter the title of the recipe: ");
            string title = Input.GetString();

            var ingredients = GetIngredients();

            Console.Write("Please enter recipe instructions: ");
            string instructions = Input.GetString();

            var categories = GetCategories();

            return new Recipe(title, ingredients, instructions, categories);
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

        static List<string> GetCategories()
        {
            var categories = new List<string>();

            Console.WriteLine("Add your first recipe category: ");
            categories.Add(GetCategory());

            bool answer = true;
            while (answer)
            {
                Console.Write("Do you want to add another recipe category? (y/n)\n" +
                "Please enter your answer: ");
                answer = Input.GetBool();
                if (answer)
                {
                    categories.Add(GetCategory());
                }
            }

            return categories;
        }

        static string GetCategory()
        {
            for (int i = 0; i < _categories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_categories[i]}");
            }

            Console.Write("Please enter a number to add recipe category: ");
            int index = Input.GetIndex(_categories);
            return _categories[index];
        }

        public void PrintRecipe()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(Title);
            Console.ResetColor();

            Console.Write("Categories: ");
            for (int i = 0; i < Categories.Count; i++)
            {
                Console.Write(Categories[i]);

                if (i < Categories.Count - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();

            foreach (Ingredient ingredient in Ingredients)
            {
                Console.WriteLine($"* {ingredient.Name}");
            }
            Console.WriteLine();

            Console.WriteLine(Instructions);
        }
    }
}

namespace Forkcast_Console
{
    internal class Ingredient
    {
        public string Name { get; set; } = "Ingredient";

        public Ingredient(string name)
        {
            Name = name;
        }

        public static Ingredient GetIngredient()
        {
            Console.Write("Please enter ingredient name: ");
            string name = Input.GetString();

            return new Ingredient(name);
        }
    }
}

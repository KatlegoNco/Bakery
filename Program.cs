using System;
using System.Collections.Generic;
using System.Linq;

namespace BakerySystem
{
    class Recipe
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    class Review
    {
        public int ID { get; set; }
        public int RecipeID { get; set; }
        public string Comment { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var recipes = new List<Recipe>();
            var reviews = new List<Review>();
            int recipeIdCounter = 1;
            int reviewIdCounter = 100;

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== 🍞 Welcome to the Bakery System ===");
                Console.WriteLine("1. Add Recipe");
                Console.WriteLine("2. Add Review");
                Console.WriteLine("3. View Recipes & Reviews");
                Console.WriteLine("4. Exit");
                Console.Write("\nSelect an option (1-4): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": // Add Recipe
                        Console.Write("\nEnter recipe name: ");
                        string recipeName = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(recipeName))
                        {
                            Console.WriteLine("⚠️ Recipe name cannot be empty!");
                        }
                        else
                        {
                            recipes.Add(new Recipe { ID = recipeIdCounter++, Name = recipeName.Trim() });
                            Console.WriteLine($"✅ Recipe '{recipeName}' added successfully!");
                        }
                        Pause();
                        break;

                    case "2": // Add Review
                        if (!recipes.Any())
                        {
                            Console.WriteLine("⚠️ No recipes found! Please add a recipe first.");
                            Pause();
                            break;
                        }

                        Console.WriteLine("\nAvailable Recipes:");
                        foreach (var r in recipes)
                            Console.WriteLine($"{r.ID}. {r.Name}");

                        Console.Write("\nEnter the Recipe ID to review: ");
                        if (int.TryParse(Console.ReadLine(), out int selectedId))
                        {
                            var selectedRecipe = recipes.FirstOrDefault(r => r.ID == selectedId);
                            if (selectedRecipe != null)
                            {
                                Console.Write($"Enter your review for '{selectedRecipe.Name}': ");
                                string comment = Console.ReadLine();

                                if (string.IsNullOrWhiteSpace(comment))
                                {
                                    Console.WriteLine("⚠️ Review cannot be empty!");
                                }
                                else
                                {
                                    reviews.Add(new Review
                                    {
                                        ID = reviewIdCounter++,
                                        RecipeID = selectedRecipe.ID,
                                        Comment = comment.Trim()
                                    });
                                    Console.WriteLine("✅ Review added successfully!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("❌ Invalid Recipe ID!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("❌ Please enter a valid numeric ID!");
                        }
                        Pause();
                        break;

                    case "3": // View Recipes & Reviews
                        Console.WriteLine("\n=== 🍰 Recipes & Reviews ===");

                        if (!recipes.Any())
                        {
                            Console.WriteLine("⚠️ No recipes have been added yet.");
                        }
                        else
                        {
                            var recipeReviews = from recipe in recipes
                                                join review in reviews
                                                on recipe.ID equals review.RecipeID into reviewGroup
                                                select new
                                                {
                                                    RecipeName = recipe.Name,
                                                    Reviews = reviewGroup.ToList()
                                                };

                            foreach (var item in recipeReviews)
                            {
                                Console.WriteLine($"\n🍩 {item.RecipeName}");
                                if (item.Reviews.Any())
                                {
                                    foreach (var rev in item.Reviews)
                                    {
                                        Console.WriteLine($"   - {rev.Comment}");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("   (No reviews yet)");
                                }
                            }
                        }
                        Pause();
                        break;

                    case "4": // Exit
                        Console.WriteLine("\n👋 Exiting Bakery System... Goodbye!");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("❌ Invalid choice! Please select between 1 and 4.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
        }
    }
}

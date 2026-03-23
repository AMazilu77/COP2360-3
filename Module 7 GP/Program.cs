using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    // this is the file path for the JSON file where the dictionary will be saved and loaded from.
    static string filePath = "animals.json";

// 
    static void Main()
    {
        Dictionary<string, List<string>> animals = LoadAnimals();

        bool running = true;

        // this prints a list of options for the user to choose from. 
        while (running)
        {
            Console.WriteLine("\n--** Animal Dictionary List **--");
            Console.WriteLine("1. Populate Dictionary");
            Console.WriteLine("2. Display Dictionary");
            Console.WriteLine("3. Remove Key");
            Console.WriteLine("4. Add New Key and Value");
            Console.WriteLine("5. Add Value to Existing Key");
            Console.WriteLine("6. Sort Keys");
            Console.WriteLine("7. Exit");
            Console.Write("Enter number choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter animal type (e.g., Dog): ");
                    string animal = Console.ReadLine();

                    Console.Write("Enter breed: ");
                    string breed = Console.ReadLine();

            // this checks if the animal type already exists in the dictionary. If it doesn't, it creates a new entry for that animal type with an empty list of breeds. Then it adds the breed to the list of breeds for that animal type and saves the updated dictionary to the JSON file.
                    if (!animals.ContainsKey(animal))
                    {
                        animals[animal] = new List<string>();
                    }

                    animals[animal].Add(breed);
                    SaveAnimals(animals);
                    Console.WriteLine($"Added {breed} to {animal} successfully!");
                    break;
// this case displays the contents of the dictionary in a readable format. It iterates through each key-value pair in the dictionary, printing the animal type (key) and its associated breeds (values) in a structured way.
                case "2":
                    Console.WriteLine("\n--** Animal Dictionary **--");

                    foreach (var pair in animals)
                    {
                        Console.WriteLine($"\n{pair.Key}:");

                        foreach (var b in pair.Value)
                        {
                            Console.WriteLine($"  - {b}");
                        }
                    }

                    Console.WriteLine();
                    break;

                case "3":
                    Console.Write("Enter animal type to remove: ");
                    string removeKey = Console.ReadLine();

                    if (animals.Remove(removeKey))
                    {
                        SaveAnimals(animals);
                        Console.WriteLine("Removed successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Key not found.");
                    }
                    break;

                case "4":
                    Console.Write("Enter new animal type: ");
                    string newAnimal = Console.ReadLine();

                    Console.Write("Enter breed: ");
                    string newBreed = Console.ReadLine();

                    animals[newAnimal] = new List<string> { newBreed };
                    SaveAnimals(animals);
                    Console.WriteLine("Added successfully!");
                    break;

                case "5":
                    Console.Write("Enter animal type: ");
                    string existingAnimal = Console.ReadLine();

                    if (animals.ContainsKey(existingAnimal))
                    {
                        Console.Write("Enter breed to add: ");
                        string addBreed = Console.ReadLine();
                        animals[existingAnimal].Add(addBreed);
                        SaveAnimals(animals);
                        Console.WriteLine("Breed added!");
                    }
                    else
                    {
                        Console.WriteLine("Animal type not found.");
                    }
                    break;

                case "6":
                    Console.WriteLine("Sorting keys...");
                    var sorted = new SortedDictionary<string, List<string>>(animals);
                    animals = new Dictionary<string, List<string>>(sorted);
                    SaveAnimals(animals);
                    Console.WriteLine("Sorted!");
                    break;

                case "7":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid.");
                    break;
            }
        }
    }

    static Dictionary<string, List<string>> LoadAnimals()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            var loadedAnimals = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json);

            if (loadedAnimals != null)
            {
                return loadedAnimals;
            }
        }

        // this is the basic starting dictionary with some default values so the file is not empty! 
        return new Dictionary<string, List<string>>
        {
            ["Dog"] = new List<string> { "Bulldog", "Poodle", "Chihuahua", "Pug" },
            ["Cat"] = new List<string> { "Bengal", "Persian", "Siamese", "Maine Coon" },
            ["Bird"] = new List<string> { "Falcon", "Parrot", "Eagle", "Sparrow" }
        };
    }

    // this method saves the current state of the dictionary to a JSON file!
    static void SaveAnimals(Dictionary<string, List<string>> animals)
    {
        string json = JsonSerializer.Serialize(animals, new JsonSerializerOptions
        {
            WriteIndented = true
        });


// this writes the JSON string to the specified file path, effectively saving the current state of the dictionary to a file that can be loaded later.
        File.WriteAllText(filePath, json);
    }
}
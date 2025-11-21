using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json; // Required for reading JSON

namespace LinuxJsonApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Define the path to the JSON file
            string filePath = "commands.json";

            // Check if file exists to prevent crashing
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Error: The file 'commands.json' was not found.");
                return;
            }

            try
            {
                // 2. Read the entire text of the file
                string jsonString = File.ReadAllText(filePath);

                // 3. Deserialize the JSON string into a List of CommandBlueprint objects
                // We use the option PropertyNameCaseInsensitive to ensure "name" matches "Name"
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                List<CommandBlueprint> commands = JsonSerializer.Deserialize<List<CommandBlueprint>>(jsonString, options);

                Console.WriteLine("=== LINUX COMMANDS LIBRARY ===");
                Console.WriteLine($"Loaded {commands.Count} commands successfully.\n");

                // 4. Loop through the list and use the Class Method to display data
                foreach (var cmd in commands)
                {
                    cmd.DisplayCommandInfo();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            // Keep console open if debugging locally
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
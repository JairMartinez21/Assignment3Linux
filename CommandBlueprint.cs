using System;

namespace LinuxJsonApp
{
    public class CommandBlueprint
    {
        // Properties matching the JSON keys
        // Using properties with { get; set; } makes them accessible for the JSON Deserializer
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string Syntax { get; set; }

        // Required Method to display the content
        public void DisplayCommandInfo()
        {
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Command:     {Name.ToUpper()} (ID: {Id})");
            Console.WriteLine($"Category:    {Category}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Example:     {Syntax}");
            Console.WriteLine("--------------------------------------------------");
        }
    }
}

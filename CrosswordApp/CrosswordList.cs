using CrosswordApp.Models;
using System.Text.Json;


using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CrosswordApp.Models;

namespace CrosswordApp
{

    // So, this class is responsible for loading and filtering, displaying and selecting all crosswords within the app. It's gonna act as a utility class which simplifies access to crossword data in crossword.json. Rather than repeatedly writing a file handling, and selection logic throughout the system, this is centralised intoa single class. Modularity.
    internal class CrosswordList
    {
        // This stores the location of the crossword data file.
        // Using a dedicated path means the file location only needs to be defined once, and can then be reused throughout the class. 
        private readonly string _path;

        // This initialises the crossword list services and defines the file path, used to store crossword data. 
        // This is constructed dynamically using AppContext.BaseDirectory to ensure that the file can always be located, regardless of where the app is installed or executed or whatnot
        public CrosswordList()
        {
            _path = Path.Combine(AppContext.BaseDirectory, "crosswords.json");
        }

        // Load all persisted crosswords; returns empty list on any error. This loads every crossword stored within the application. The method acts as the primary data is retrived and used whenever. 
        public List<CrosswordPersist> LoadAll()
        {
            try
            {
                // Before attempting to load data, this method verifies that the crossword file exists; if it doesn't exist, an empty list is returned. 
                if (!File.Exists(_path)) return new List<CrosswordPersist>();
                var json = File.ReadAllText(_path);

                // This checks whether the file contains any usable data. If the file is empty, an empty collection is returned rather than attempting to process invalid content. 
                if (string.IsNullOrWhiteSpace(json)) return new List<CrosswordPersist>();
                var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                // This converts the json data into a collection of crossword objects. So, the app is able to manipulate crossword info. 
                var list = JsonSerializer.Deserialize<List<CrosswordPersist>>(json, opts);
                return list ?? new List<CrosswordPersist>();
            }
            catch
            {
                return new List<CrosswordPersist>();
            }
        }

        // only published crosswords
        public List<CrosswordPersist> LoadPublished()
        {
            var all = LoadAll();
            return all.Where(c => c?.Published == true).ToList();
        }

        // Displays a simple numbered list (returns count shown)
        public int DisplayList(IEnumerable<CrosswordPersist> items)
        {
            var arr = items?.ToArray() ?? Array.Empty<CrosswordPersist>();
            if (arr.Length == 0)
            {
                Console.WriteLine("No crosswords available.");
                return 0;
            }

            for (int i = 0; i < arr.Length; i++)
            {
                var cw = arr[i];
                Console.WriteLine($"{i + 1}. {cw.Title}  Difficulty: {cw.Difficulty}  Published: {cw.Published}");
            }

            return arr.Length;
        }

        // Prompts user to select an index from the provided list.
        // Returns the selected CrosswordPersist or null if cancelled/invalid.
        public CrosswordPersist? PromptSelect(IList<CrosswordPersist> items)
        {
            if (items == null || items.Count == 0) return null;

            Console.WriteLine();
            Console.Write("Enter number to select, or press Esc to cancel: ");
            var key = Console.ReadKey(intercept: true);
            Console.WriteLine();
            if (key.Key == ConsoleKey.Escape) return null;

            if (int.TryParse(key.KeyChar.ToString(), out int idx) && idx >= 1 && idx <= items.Count)
            {
                return items[idx - 1];
            }

            Console.WriteLine("Invalid selection.");
            return null;
        }
    }
}
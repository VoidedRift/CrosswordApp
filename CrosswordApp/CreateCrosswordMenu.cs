using CrosswordApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CrosswordApp
    // BIG file here. The CreateCrosswordMenu is responsible all for crossword creation and the admin side. It's made to provide a sleek interface which is gonna allow admins to create crosswords, the point of the system. 
    // This class is created to seperate crossword management for everything else. My code is modular, so this follows a similar trend. Also supports difficulty enhancement with categorising the puzzles as easy, medium, hard.
{
    internal class CreateCrosswordMenu
    {
        // Here is our entry point. When this method is called by an admin selecting 'Create Crossword' from the AdminMenu, this method launches the crossword creation process.
        public void Show()
        {
            Console.Clear();
            Console.WriteLine("Welcome to Crossword Creator");
            Console.WriteLine("---------------------------");

            // This is where the admin enters the title for the crossword, if nothing entered, default value of "" is assigned. 
            Console.Write("Title: ");
            string title = Console.ReadLine()?.Trim() ?? "Untitled";

            // Define grid size. I mad the grid size in between 3-25 because a 26 grid crossword took AGES to load as I use console.clear() with every iteration / movement. Still, its big enough for what users want to do. E.g., prem teams.
            int rows = PromptInteger("Rows", 5, 3, 25);
            int columns = PromptInteger("Columns", 5, 3, 25);            
            
            // Admin assigns difficulty, supports the enhancement while also being crucial to make the score later. 
            Console.Write("Difficulty (Easy/Medium/Hard) [Easy]: ");
            string? difficulty = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(difficulty))
            {
                difficulty = "Easy";
            }

            // New crossword objects created. As you can see, its empty.
            var crossword = new Crossword(
                title,
                columns,
                rows,
                difficulty);

            // Now controls passed to the editor. So they can choose where words are placed.
            EditGridLoop(crossword);
        }

        // This method is gonna validate all the numeric input required when creating a crossword. So no 26 or... 27 grids...
        // Rather than accepting any value by the user, only valid numbers in a specific range can be used. 
        private static int PromptInteger(
            string label,
            int defaultValue,
            int minimum,
            int maximum)
        {
            while (true)
            {
                Console.Write($"{label} [{defaultValue}]: ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    return defaultValue;
                }

                // Here's the validation. So, we check if the input is valid. 
                if (int.TryParse(input, out int value) &&
                   
                    // Boundry checking. Prevent invalid grids from being created. 
                    value >= minimum &&
                    value <= maximum)
                {
                    return value;
                }

                Console.WriteLine(
                    $"Enter a number between {minimum} and {maximum}.");
            }
        }

        // 3rd Method. Serves as the main crossword editor. This allows admins to  move about the grid, place words and save work.
        private static void EditGridLoop(Crossword crossword)
        {

            // Declares variables to store current position on the grid.
            // Effectively makes a cursor to navigate. Bit crude, but it works sound.
            int selectedRow = 0;
            int selectedColumn = 0;

            // While loop so editor remains active until the admin chooses to save or cancel. This allows multiple words to seemlessly be added to crossword in the same session.
            while (true)
            {
                // Grid is redrawn after every action. Took too long to figure why it wasn't refreshing. This provides immediate visuals to user in crossword creation. 
                Console.Clear();
                DrawGrid(crossword, selectedRow, selectedColumn);

                Console.WriteLine();
                Console.WriteLine(
                    "Use arrows keys to move. Enter = assign word. " +
                    "S = Save & Finalize. Esc = Cancel.");


                // Ok. These are the movement controls. Its pretty simple, all you need to know is that it allows movement around the crossword, incrementing and decrementing the column and row by 1 each time, and the above boundry checks prevent cursor from leaving the grid. 
                ConsoleKey pressedKey = Console.ReadKey(intercept: true).Key;

                if (pressedKey == ConsoleKey.LeftArrow)
                {
                    selectedColumn = Math.Max(0, selectedColumn - 1);
                }
                else if (pressedKey == ConsoleKey.RightArrow)
                {
                    selectedColumn = Math.Min(
                        crossword.Width - 1,
                        selectedColumn + 1);
                }
                else if (pressedKey == ConsoleKey.UpArrow)
                {
                    selectedRow = Math.Max(0, selectedRow - 1);
                }
                else if (pressedKey == ConsoleKey.DownArrow)
                {
                    selectedRow = Math.Min(
                        crossword.Height - 1,
                        selectedRow + 1);
                }
                else if (pressedKey == ConsoleKey.Enter)
                {

                    // This allows the admin to place a word AT the selected cell. 
                    AssignWordAtCursor(
                        crossword,
                        selectedRow,
                        selectedColumn);
                }

                // Save crossword.
                else if (pressedKey == ConsoleKey.S)
                {
                    SaveCrossword(crossword);
                    break;
                }

                // Cancel crossword
                else if (pressedKey == ConsoleKey.Escape)
                {
                    Console.WriteLine();
                    Console.WriteLine("Cancel without saving? (Y/N)");

                    ConsoleKey confirmation =
                        Console.ReadKey(intercept: true).Key;

                    if (confirmation == ConsoleKey.Y)
                    {
                        break;
                    }
                }
            }
        }
        
        // Displayed at the top of the screen, helping the admin to see the settings during creation. You can't change them, but this can be scaled asp
        private static void DrawGrid(
            Crossword crossword,
            int selectedRow,
            int selectedColumn)
        {

            // Info is displayed at the top of the screen. 
            Console.WriteLine(
                $"{crossword.Title}  " +
                $"({crossword.Width}x{crossword.Height})  " +
                $"Difficulty: {crossword.Difficulty}");
            Console.WriteLine();

            Console.Write("   ");

            // This is a for loop. For however many columns the user picks, those columns will be presented on the grid.
            for (int column = 0; column < crossword.Width; column++)
            {
                Console.Write($"{column % 10} ");
            }

            Console.WriteLine();

            // Same for rows, input from user presents the amount of rows. Row must also be less than the max height of crossword, 25, to prevent massive crosswords that take ages to load. 
            for (int row = 0; row < crossword.Height; row++)
            {
                Console.Write($"{row % 10}  ");

                for (int column = 0; column < crossword.Width; column++)
                {
                    char character = crossword.Grid[row, column];

                    // The active cell is hightlighted. So you can see what cell youse are on.

                    if (row == selectedRow && column == selectedColumn)
                    {
                        DrawSelectedCell(character);
                    }
                    else
                    {
                        Console.Write(
                            $"{(character == ' ' ? '.' : character)} ");
                    }
                }

                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("Assigned words / clues:");

            for (int entryIndex = 0;
                 entryIndex < crossword.Entries.Count;
                 entryIndex++)
            {

            // List of all assigned words are below the grid. 
                var entry = crossword.Entries[entryIndex];

                Console.WriteLine(
                    $"{entryIndex + 1}. " +
                    $"({entry.Row},{entry.Col}) " +
                    $"{entry.Direction} \"{entry.Word}\" - {entry.Clue}");
            }
        }

        // Another method. THis one highlists the currently selected grid location
        private static void DrawSelectedCell(char character)
        {

            // Defines the foreground and background.
            var originalForeground = Console.ForegroundColor;
            var originalBackground = Console.BackgroundColor;

            // Creates a constrating colour scheme. What's more contrasting than black and white? This hjighlighting is used because black on black navigation is pretty hard as crosswords grow larger, and admins can make the crosswords inaccurate. 
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;

            Console.Write($"{(character == ' ' ? '.' : character)} ");

            Console.ForegroundColor = originalForeground;
            Console.BackgroundColor = originalBackground;
        }
        // Method. Allows admin to create crossword entry. Very important because it handles the word placement and clue creation. 
        private static void AssignWordAtCursor(
            Crossword crossword,
            int row,
            int column)
        {
            Console.Clear();
            DrawGrid(crossword, row, column);

            // Instructions, if admin clicks enter, this locks him into the row and column and tells them to insert word.
            Console.WriteLine();
            Console.WriteLine($"Assign word starting at ({row},{column})");

            // Admin is going to choose whether the word should run accross or down.
            Direction direction = PromptDirection();

            // Answer is entered and then converted to uppercase. 
            Console.Write("Word (letters only): ");
            string word = (Console.ReadLine() ?? string.Empty)
                .Trim()
                // Converting answers in a consistent format is always..... consistent. 
                .ToUpper();

            if (string.IsNullOrWhiteSpace(word))
            {
                return;
            }

            // The admin then enters the clue associated with the answer, which is then displayed to players later.
            Console.Write("Clue: ");
            string clue = Console.ReadLine() ?? string.Empty;

            // If statement. Before the insertion, the system is going to verify if the word fits isnide the grid, if those letters are not overwritten.
            if (!crossword.CanPlaceWord(row, column, direction, word))
            {
                Console.WriteLine(
                    "Cannot place word here (out of bounds or conflicts). " +
                    "Press any key to continue...");
                Console.ReadKey(intercept: true);
                return;
            }

            // If validation suceeds, the word and clue are added to crossword. This is going to automatically update the grid. 
            crossword.PlaceWord(
                row,
                column,
                direction,
                word,
                clue);
        }

        // This determines the direction of crossword.
        private static Direction PromptDirection()
        {
            // Desperately needed, method repeatedly requests input until a valid option is supplied. 
            while (true)
            {
                Console.Write("Direction (A=Across / D=Down) [A]: ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input) ||
                    input.ToUpper().StartsWith("A"))
                {
                    return Direction.Across;
                }

                if (input.ToUpper().StartsWith("D"))
                {
                    return Direction.Down;
                }

                Console.WriteLine("Enter A or D.");
            }
        }

        // This method handles peristing crossword data. 
        private static void SaveCrossword(Crossword crossword)
        {
            // Check for admin to decide whether the crossword should be avalible to players.
            Console.WriteLine();
            Console.Write("Publish crossword now? (Y/N) [N]: ");

            string? publishInput = Console.ReadLine();
            bool publish = !string.IsNullOrWhiteSpace(publishInput) &&
                           publishInput.Trim().ToUpper().StartsWith("Y");

            // Transfers are responsible to the save system.
            FinalizeAndSave(crossword, publish);

            string message = publish
                ? "Crossword saved and published to crosswords.json. " +
                  "Press any key to return..."
                : "Crossword saved (draft) to crosswords.json. " +
                  "Press any key to return...";

            Console.WriteLine(message);
            Console.ReadKey(intercept: true);
        }

        // This method prepares the crossword for permanent storage to the json file. 
        private static void FinalizeAndSave(
            Crossword crossword,
            bool publish)
        {
            // This replaces the unused cells with a '#', making black squares.
            crossword.FinalizeGrid();

            try
            {
                var filePath = Path.Combine(
                    AppContext.BaseDirectory,
                    "crosswords.json");

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                // The 2d array is converted to a string. This has to happen because the json handles stringes more effecively than any other multi-d arrays. 
                var gridRows = ConvertGridToRows(crossword);
                
                // Simplified storage object is creating.
                var crosswordToSave = new CrosswordPersist
                {
                    Title = crossword.Title,
                    Width = crossword.Width,
                    Height = crossword.Height,
                    Difficulty = crossword.Difficulty,
                    Grid = gridRows,
                    Entries = crossword.Entries,
                    Published = publish
                };

                // Existing puzzles are loaded before they save, preventing the previously created puzzles from being overwritten. 
                var crosswords = LoadExistingCrosswords(filePath);
                crosswords.Add(crosswordToSave);

                var json = JsonSerializer.Serialize(crosswords, options);

                // This updates crossword collection is written back to my crosswords.json file.
                File.WriteAllText(filePath, json);
            }
            catch
            {
                // Ignore write errors for now.
            }
        }

        // This method is going to convert the crossword grid into a format suitable for json storage to the json file.
        // But why is this needed?
        // Well, a 2d array like char[,] is less convinent to seralise. So, if we convert each row of the array to a string, that produces a cleaner and more readable json file.
        private static string[] ConvertGridToRows(Crossword crossword)
        {
            var rows = new string[crossword.Height];

            for (int row = 0; row < crossword.Height; row++)
            {
                var characters = new char[crossword.Width];

                for (int column = 0; column < crossword.Width; column++)
                {
                    characters[column] = crossword.Grid[row, column];
                }

                rows[row] = new string(characters);
            }

            return rows;
        }
        
        // This loads all the previously stored crosswords from the file. 
        private static List<CrosswordPersist> LoadExistingCrosswords(
            string filePath)
        {
            // This IF statement checks if the crossword file exists before reading.
            if (!File.Exists(filePath))
            {
                return new List<CrosswordPersist>();
            }

            string existingJson = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(existingJson))
            {
                return new List<CrosswordPersist>();
            }

            try
            {
                // If file exists, the converts are stored back into crossword objects.
                return JsonSerializer.Deserialize<List<CrosswordPersist>>(
                    existingJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<CrosswordPersist>();
            }
            catch
            {
                // If deserialization fails, start with an empty list.
                return new List<CrosswordPersist>();
            }
        }
    }
}

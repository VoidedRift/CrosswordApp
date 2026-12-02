using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using CrosswordApp.Services;
using CrosswordApp.Models;

namespace CrosswordApp
{
    // The UserMenu class provides the user interface for regular users to list and play crosswords.
    // It allows users to view published crosswords, complete those crosswords and generate their own leaderboard scores based on submitted answers. This is the largest class in the system, by over 300 lines. Help.
    // It controls the entire gameplay experience from puzzle selection through score calculation. If I did this again, I would break this class down into smaller components. But, it works fow now.
    // I designed this to act as the plahyer interace while keeping the authentication and crossword creation actions seperate. It implements all of my chosen enhancements for SAD, difficulty categories, timers and leaderboards.
    internal class UserMenu
    {
        // These services are gonna provide access to the authentication and leaderboard functions by calling their classes.
        // LoginService is identifiying who the currently logged in user is, while LeaderboardService is gonna handle the score calculations and storage.
        // By using dedicated services, gameplay remains seperare from data management, prompting maintenance. 
        private readonly LoginService _loginService;
        private readonly LeaderboardService _leaderboard = new();

        // New Constructor. This initalises the player menu and is gonna provide access to the existing login session. This ensures that actions, such as score submissions, can be linked to current user.
        public UserMenu(LoginService loginService)
        {
            _loginService = loginService;
        }

        // This method is acting as the actual main menu.
        // After logging in, users are presented with options to either play a crossword via List Crosswords or logout. 
        public void Show()
        {
            // Menu options. 
            var menuOptions = new[] { "List Crosswords", "Logout" };

            // This loop allows users to perform multiple actions without restarting the application. It continues until the user chooses to logout.
            while (true)
            {
                // SelectedIndex is back. Explained this in detail in menu.cs, but going over again.
                int selectedIndex = NavigateMenu("User Menu", menuOptions);

                // SelectedIndex is 0, defaults as List Crosswords.
                // If selectedIndex stays 0, published list of crosswords is pasted. 
                if (selectedIndex == 0)
                {
                    Console.Clear();
                    ShowPublishedListAndPlay();
                }
                else
                // Else, logout. 
                {
                    _loginService.Logout();
                    break;
                }
            }
        }
        
        // Above IF loop calls this. This method loads all******* the avalible crossword puzzles and allows those players to select one crossword for gamplay purposes.
        // Acts as a bridge between storage and gameplay. Essential for functionality. 
        private void ShowPublishedListAndPlay()
        {
            // Draws crosswords from crosswords.json. Again, stores as array in code, seralises into json, and deseralises back into array. This is the main data storage for the app. Json files HATE arrays. Ts is because the arrays created 'practical friction at scaleeee.'
            string filePath = Path.Combine(
                AppContext.BaseDirectory,
                "crosswords.json");

            if (!File.Exists(filePath))
            {
                Console.WriteLine("No crosswords found.");
                WaitForKey();
                return;
            }

            List<CrosswordPersist> crosswords;

            try
            {
                string json = File.ReadAllText(filePath);

                // Here is deseralisation. All this does is convert json into crossword objects so system and user can manipulate and interact with them. 
                crosswords = JsonSerializer.Deserialize<List<CrosswordPersist>>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new List<CrosswordPersist>();
            }
            catch
            {
                Console.WriteLine("Failed to load crosswords.");
                WaitForKey();
                return;
            }
            // This variable ensures that only crosswords with the published flag are shown to playuers. Draft puzzles remain hidden from any standard users. This is gonna support the publishing workflow I introduced. 
            var publishedCrosswords =
                crosswords.FindAll(crossword => crossword.Published);

            // If statement to display basic information before the selection. This supports the difficulty categories enhancement by allowing users to choose puzzles that match their skill level. 
            if (publishedCrosswords.Count == 0)
            {
                // Error statement if no published crosswords are avalible. 
                Console.WriteLine("No published crosswords available.");
                WaitForKey();
                return;
            }

            // Header
            Console.WriteLine("Published crosswords:");

            // Uses crossword index. If statement above is true, this loop will display all the published crosswords with their titles and difficulty levels. This allows users to make informed decisions about which crossword to play based on their preferences and skill level.
            for (int crosswordIndex = 0;
                 crosswordIndex < publishedCrosswords.Count;
                 crosswordIndex++)
            {
                var crossword = publishedCrosswords[crosswordIndex];

                // Records difficulty and title of each crossword. This is gonna support the difficulty categories enhancement by allowing users to choose puzzles that match their skill level.
                Console.WriteLine(
                    $"{crosswordIndex + 1}. {crossword.Title}  " +
                    $"Difficulty: {crossword.Difficulty}");
            }

            // Prompts user to enter crossword / play crossword by entering number. Done by reading user input with Console.ReadKey. If user presses Esc, they are returned to the main menu. If they enter a valid number, the selected crossword is passed to the PlayCrosswordInteractive method for gameplay.
            Console.WriteLine();
            Console.Write("Enter number to play, or press Esc to return: ");

            var key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Escape)
            {
                return;
            }

            // This IF statement checks if the user input is a valid number corresponding to a published crossword. If the input is valid, it retrieves the selected crossword and calls the PlayCrosswordInteractive method to start the gameplay.
            if (int.TryParse(key.KeyChar.ToString(), out int selectedNumber) &&
                selectedNumber >= 1 &&
                selectedNumber <= publishedCrosswords.Count)
            {
                var selectedCrossword =
                    publishedCrosswords[selectedNumber - 1];
                    publishedCrosswords[selectedNumber - 1];

                // Starts gameplay
                PlayCrosswordInteractive(selectedCrossword);
            }
        }

        // This method handles the interactive gameplay experience for a selected crossword puzzle. It manages the game loop, user input, and grid display.
        private void PlayCrosswordInteractive(CrosswordPersist crossword)
        {
            // This is to build the puzzle grid. It creates two layers. A hidden solution grid from the .json file. With all the answers correlating to the user's grid. And a visible blank player grid that the user can interact with and fill in. The solution grid stores correct answers, and the player grid stores user input
            // This seperation prevents any answers from being visible and ruin the point of the gameplay loop.
            (int height, int width) = GetGridSize(crossword);

            char[,] solutionGrid = BuildSolutionGrid(crossword, height, width);
            char[,] playerGrid = BuildPlayerGrid(solutionGrid);

            // This finds the first playable cell in the solution grid, which is the first cell that is not a black square ('#'). It returns the row and column indices of that cell, which will be used to position the cursor for user input.
            (int currentRow, int currentColumn) =
                FindFirstPlayableCell(solutionGrid);

            Console.Clear();
            Console.WriteLine(
                $"Playing: {crossword.Title}  " +
                $"Difficulty: {crossword.Difficulty}");
            Console.WriteLine(
                // This is the controls for the user. It explains how to navigate the grid, enter letters, erase letters, submit answers, and cancel the puzzle. This is essential for user experience and ensures that players understand how to interact with the crossword puzzle effectively.
                "Controls: Arrow keys to move, letters to type, " +
                "Backspace to erase, Enter to submit, Esc to cancel.");
            Console.WriteLine(
                "Fill letters into the grid. Press Enter to submit when done.");
            Console.WriteLine();

            // Begins timing the crossword attempt. Directly implements the time enhancement. This recorded time is later used for leaderboard rankings and score calculations.
            var stopwatch = Stopwatch.StartNew();

            // The puzzle will remain active until its either: submitted or cancelled. This wile loop ensures the user can interact with the crossword until complete. 
            while (true)
            {
                // This method draws the current state of the player grid, highlighting the selected cell. It also displays the clues for the crossword entries. This provides visual feedback to the user and allows them to see their progress as they fill in the crossword.
                DrawPlayerGrid(
                    solutionGrid,
                    playerGrid,
                    currentRow,
                    currentColumn,
                    crossword.Entries);

                var key = Console.ReadKey(intercept: true);

                // If escape, gives option to cancel puzzle. If confirmed, breaks.
                if (key.Key == ConsoleKey.Escape)
                {
                    if (Confirm("Cancel puzzle? (Y/N)"))
                    {
                        break;
                    }

                    continue;
                }

                // If enter, gives option to submit puzzle. If confirmed, calls SubmitAttempt method to process.
                if (key.Key == ConsoleKey.Enter)
                {
                    if (SubmitAttempt(
                        crossword,
                        playerGrid,
                        stopwatch))
                    {
                        return;
                    }

                    continue;
                }
                // If arrow keys pressed, moves cursor across the grid to press letters. If backspace pressed, erases letter in current cell. 
                if (key.Key == ConsoleKey.LeftArrow)
                {
                    MoveCursorLeft(
                        solutionGrid,
                        ref currentRow,
                        ref currentColumn);
                }
                else if (key.Key == ConsoleKey.RightArrow)
                {
                    MoveCursorRight(
                        solutionGrid,
                        ref currentRow,
                        ref currentColumn);
                }
                else if (key.Key == ConsoleKey.UpArrow)
                {
                    MoveCursorUp(
                        solutionGrid,
                        ref currentRow,
                        ref currentColumn);
                }
                else if (key.Key == ConsoleKey.DownArrow)
                {
                    MoveCursorDown(
                        solutionGrid,
                        ref currentRow,
                        ref currentColumn);
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    EraseCurrentCell(
                        solutionGrid,
                        playerGrid,
                        ref currentRow,
                        ref currentColumn);
                }
                else
                // If letter key is pressed, enters letter in current cell. 
                {
                    EnterLetter(
                        key.KeyChar,
                        solutionGrid,
                        playerGrid,
                        ref currentRow,
                        ref currentColumn);
                }
            }
        }

        // Processes a completed crossword submisison. This method creates the player's attempt record, calculates the score based on the number of correct entries and the time taken, and updates the leaderboard. It also displays the results to the user.
        private bool SubmitAttempt(
            CrosswordPersist crossword,
            char[,] playerGrid,
            Stopwatch stopwatch)
        {
            // Confirmation promt. Allows players to avoid accidenctly submitting something. Only answers to Y or N. If Y, submits and pastes to .json file. If N, returns to crossword. 
            Console.WriteLine();
            Console.Write("Submit answers? (Y/N): ");

            var confirmation = Console.ReadKey(intercept: true);
            Console.WriteLine();

            if (confirmation.Key != ConsoleKey.Y)
            {
                return false;
            }

            // Record completion time. 
            stopwatch.Stop();

            int totalEntries = crossword.Entries?.Count ?? 0;
            // Calculates correct answers, compares user grid to the completed grid. 
            int correctEntries = CountCorrectEntries(
                playerGrid,
                crossword.Entries);

            // Creates a new attempt record which stores all the key variables like User, time, and title. 
            var attempt = new Attempt
            {
                Username = _loginService.CurrentUser ?? "unknown",
                CrosswordTitle = crossword.Title,
                StartTimeUtc = DateTime.UtcNow - stopwatch.Elapsed,
                EndTimeUtc = DateTime.UtcNow,
                DurationSeconds = (int)stopwatch.Elapsed.TotalSeconds,
                SubmittedAnswers = ExtractSubmittedAnswers(
                    playerGrid,
                    crossword.Entries),
                IsComplete = true
            };

            // This is gonna calculate the score. I weighted it in a certain way for testing but can always change it later. Good call is to give correctness more weight because you can just submit a crossword straight away and get 600~ points with no correct answers and a user who takes 20 mins and gets all correct gets 300~. 
            attempt.Score = ScoreCalculator.CalculateScore(
                crossword.Difficulty,
                attempt.DurationSeconds,
                correctEntries,
                totalEntries);

            // Supports my SAD enhancements. Both leaderboard and difficulty scaling, links back to score too. 
            // This storage method is going to persist the plahyers result in the json file. Allowing user rankings to remain avalible across all sessions in the future. 
            _leaderboard.SaveOrUpdateAttempt(attempt);

            // This draws from json to show the players results. This is gonna give them immediate feedback on their results. Could potentially add the ones they got right or wrong, and the correct answers. That shows scalability in the future. 
            Console.WriteLine(
                $"Completed. Time: {attempt.DurationSeconds}s  " +
                $"Correct: {correctEntries}/{totalEntries}  " +
                $"Score: {attempt.Score}");
            Console.WriteLine();
            Console.WriteLine("Leaderboard for this crossword:");

            // Variable made for topm attempts. Draws it from attempts.json. 
            var topAttempts =
                _leaderboard.GetTopForCrossword(crossword.Title, 10);

            for (int attemptIndex = 0;
                 attemptIndex < topAttempts.Count;
                 attemptIndex++)
            {
                var leaderboardAttempt = topAttempts[attemptIndex];

                Console.WriteLine(
                    $"{attemptIndex + 1}. " +
                    $"{leaderboardAttempt.Username} - " +
                    $"{leaderboardAttempt.Score} pts " +
                    $"({leaderboardAttempt.DurationSeconds}s)");
            }

            Console.WriteLine();
            WaitForKey();

            return true;
        }

        // A method calculate how many crossword answers are correct. 
        private static int CountCorrectEntries(
            char[,] playerGrid,
            List<CrosswordEntry> entries)
        {
            // Each stored answer is compared with the player's submitted entry 
            int correctEntries = 0;

            for (int entryIndex = 0;
                 entryIndex < entries.Count;
                 entryIndex++)
            {
                var entry = entries[entryIndex];
                string answer = ReadWordFromGrid(playerGrid, entry);

                if (!string.IsNullOrWhiteSpace(answer) &&
                    // Each stored answer is compared with the player's submitted entry. It's case-insensitive to prevent confusion between grid and answers. As in the grid all letters are stored as caps. 
                    // This is needed bc result contributes to the score calcs. It's a necessity. 
                    string.Equals(
                        answer,
                        entry.Word,
                        StringComparison.OrdinalIgnoreCase))
                {
                    correctEntries++;
                }
            }

            return correctEntries;
        }

        // Here's another method. This is gonna retrive the dimensions of the crossword. So, it's needed because loaded crossword data is gonna come from multiple sources. The console, the json, the player and solution grids etc. This is gonna ensure that the grid dimension is CONSISTENT before gameplay begins.
        private static (int height, int width) GetGridSize(
            CrosswordPersist crossword)
        {
            int height = Math.Max(0, crossword.Height);
            int width = Math.Max(0, crossword.Width);

            if (crossword.Grid != null && crossword.Grid.Length > 0)
            {
                height = crossword.Grid.Length;
                width = crossword.Grid[0].Length;
            }

            return (height, width);
        }

        // Another method. This is going to build / create the completed crossword grid, filled with user answers for answer validation. 
        private static char[,] BuildSolutionGrid(
            CrosswordPersist crossword,
            int height,
            int width)
        {
            var solutionGrid = new char[height, width];

            // This loads all correct crossword answers into memory and that grid remains hidden from the player. This is done because if you seperate splution data from the player input, the player doesn't know about 
            for (int row = 0; row < height; row++)
            {
                string rowText = crossword.Grid != null &&
                                 row < crossword.Grid.Length
                    ? crossword.Grid[row]
                    : new string('#', width);

                for (int column = 0; column < width; column++)
                {
                    solutionGrid[row, column] =
                        column < rowText.Length
                            ? rowText[column]
                            : '#';
                }
            }

            return solutionGrid;
        }

        // BuildPlayerGrid is going to create the grid that is displayed to the player. Playable squads contain '' while bblocked squares contain '#'. So, this mirrors the crossword structure while keeping the answers hidden. 
        private static char[,] BuildPlayerGrid(char[,] solutionGrid)
        {
            int height = solutionGrid.GetLength(0);
            int width = solutionGrid.GetLength(1);
            var playerGrid = new char[height, width];

            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    playerGrid[row, column] =
                        solutionGrid[row, column] == '#'
                            ? '#'
                            : ' ';
                }
            }

            return playerGrid;
        }

        //  Here, it locates the first valid crossword cell. It does this because it automatically positions the cursor / current user position at that first avalible space, so the user knoiw what they are doing / where they are on the grid. Just reasonable. 
        private static (int row, int column) FindFirstPlayableCell(
            char[,] solutionGrid)
        {
            int height = solutionGrid.GetLength(0);
            int width = solutionGrid.GetLength(1);

            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    if (solutionGrid[row, column] != '#')
                    {
                        return (row, column);
                    }
                }
            }

            return (0, 0);
        }
        
        // This renders the crossword board during the gameplay. ITs bascially the GUI of the application, displaying the gtid coordinates, entered letters, valid and invalid squares as you go. 
        private static void DrawPlayerGrid(
            char[,] solutionGrid,
            char[,] playerGrid,
            int selectedRow,
            int selectedColumn,
            List<CrosswordEntry>? entries)
        {
            Console.Clear();

            int height = solutionGrid.GetLength(0);
            int width = solutionGrid.GetLength(1);

            // set cursor at avalible space.
            Console.SetCursorPosition(0, Console.CursorTop);

            Console.Write("   ");

            for (int column = 0; column < width; column++)
            {
                Console.Write($"{column % 10} ");
            }

            Console.WriteLine();

            for (int row = 0; row < height; row++)
            {
                Console.Write($"{row % 10}  ");

                for (int column = 0; column < width; column++)
                {
                    char solution = solutionGrid[row, column];
                    char displayedCharacter = playerGrid[row, column];

                    if (solution == '#')
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("# ");
                        Console.ResetColor();
                    }
                    else if (row == selectedRow &&
                             column == selectedColumn)
                    {
                        DrawSelectedCell(displayedCharacter);
                    }
                    else
                    {
                        Console.Write(
                            $"{(displayedCharacter == ' '
                                ? '.'
                                : displayedCharacter)} ");
                    }
                }

                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("Clues:");

            if (entries != null)
            {
                for (int entryIndex = 0;
                     entryIndex < entries.Count;
                     entryIndex++)
                {
                    var entry = entries[entryIndex];

                    // Clue display here. Fix later, clues aren't showing up in final use. 
                    Console.WriteLine(
                        $"{entryIndex + 1}. " +
                        $"({entry.Direction}) {entry.Clue}  " +
                        $"Length: {entry.Word?.Length ?? 0}");
                }
            }

            Console.WriteLine();
            Console.Write("Type letters; Enter to submit; Esc to cancel. ");
        }

        // This highlights active cell. Basically does the same thing I mentioned in the adminmenu / crossword creator. Highlights active cell in white by making an og background and foreground variable. changing those to black. Then we draw on a new foreground and background colour. The foreground is whereever your cursor is, and that selected cell turnms white, everything else stays black. White background, black text, easy visibility. 
        private static void DrawSelectedCell(char character)
        {
            var originalForeground = Console.ForegroundColor;
            var originalBackground = Console.BackgroundColor;

            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;

            Console.Write($"{(character == ' ' ? '.' : character)} ");

            Console.ForegroundColor = originalForeground;
            Console.BackgroundColor = originalBackground;
        }

        // Extracts word from players grid. This is gonna allow submitted answers to be evaluated against the chosen solution. Without this method, answer validation would require a complex and repeated logic throughout my entire code! That's well beyond the scope of the project and the time I can afford to dedicate to this. So, I'm using this more simple, but working, method. 
        private static string ReadWordFromGrid(
            char[,] grid,
            CrosswordEntry entry)
        {
            var answer = new StringBuilder();

            for (int letterIndex = 0;
                 letterIndex < entry.Word.Length;
                 letterIndex++)
            {
                int row = entry.Direction == Direction.Across
                    ? entry.Row
                    : entry.Row + letterIndex;

                int column = entry.Direction == Direction.Across
                    ? entry.Col + letterIndex
                    : entry.Col;

                answer.Append(grid[row, column] == ' '
                    ? ' '
                    : grid[row, column]);
            }

            return answer.ToString().Trim();
        }

        // This collects all answers answered by the player. As it's function, it creates a dictionart containing every submitted crossword responsem in the entire json file. These answers are then stored within a players attempt record in attempts.json. Ofc, this is needed to support leaderboard rankings.  
        private static Dictionary<string, string> ExtractSubmittedAnswers(
            char[,] playerGrid,
            List<CrosswordEntry>? entries)
        {
            var answers = new Dictionary<string, string>();

            if (entries == null)
            {
                return answers;
            }

            for (int entryIndex = 0;
                 entryIndex < entries.Count;
                 entryIndex++)
            {
                answers[$"{entryIndex}"] =
                    ReadWordFromGrid(playerGrid, entries[entryIndex]);
            }

            return answers;
        }

        // Erases current cell. If cell is nothing, then you move into the nearest free cell automatically, prevents players from entering anything in invalid cells. 
        private static void EraseCurrentCell(
            char[,] solutionGrid,
            char[,] playerGrid,
            ref int row,
            ref int column)
        {
            if (solutionGrid[row, column] != '#')
            {
                playerGrid[row, column] = ' ';
                MoveCursorLeft(solutionGrid, ref row, ref column);
            }
        }

        // This then handles the letter entry of the entire system. 
        private static void EnterLetter(
            char character,
            char[,] solutionGrid,
            char[,] playerGrid,
            ref int row,
            ref int column)
        {
            // Only letters are allowed. Numbers and special characters are refjected. THis prevents ionvalid crossword responses. 
            if (!char.IsControl(character) &&
                char.IsLetter(character) &&
                solutionGrid[row, column] != '#')
            {
                playerGrid[row, column] =
                    char.ToUpperInvariant(character);

                // After entering a character. This command automatically moves the cursor forward (right by one space). 
                MoveCursorRight(solutionGrid, ref row, ref column);
            }
        }

        // This handles the deletion of entered letters. Say you are unhappy with your chosen letter. You press the left key and go backwards to your previous space. Then, upon pressing backspace, the letter in that space is deleted. 
        private static void MoveCursorLeft(
            char[,] grid,
            ref int row,
            ref int column)
        {
            int height = grid.GetLength(0);
            int width = grid.GetLength(1);
            int startingRow = row;
            int startingColumn = column;

            do
            {
                if (column > 0)
                {
                    column--;
                }
                else if (row > 0)
                {
                    row--;
                    column = width - 1;
                }
                else
                {
                    row = startingRow;
                    column = startingColumn;
                    break;
                }
            }
            while (grid[row, column] == '#');
        }

        // This is a repeat of the above, just with right instead of left.
        private static void MoveCursorRight(
            char[,] grid,
            ref int row,
            ref int column)
        {
            int height = grid.GetLength(0);
            int width = grid.GetLength(1);
            int startingRow = row;
            int startingColumn = column;

            do
            {
                if (column < width - 1)
                {
                    column++;
                }
                else if (row < height - 1)
                {
                    row++;
                    column = 0;
                }
                else
                {
                    row = startingRow;
                    column = startingColumn;
                    break;
                }
            }
            while (grid[row, column] == '#');
        }

        // Delete cells above. 
        private static void MoveCursorUp(
            char[,] grid,
            ref int row,
            ref int column)
        {
            int startingRow = row;

            do
            {
                if (row > 0)
                {
                    row--;
                }
                else
                {
                    row = startingRow;
                    break;
                }
            }
            while (grid[row, column] == '#');
        }
        // Delete cells down. 
        private static void MoveCursorDown(
            char[,] grid,
            ref int row,
            ref int column)
        {
            int height = grid.GetLength(0);
            int startingRow = row;

            do
            {
                if (row < height - 1)
                {
                    row++;
                }
                else
                {
                    row = startingRow;
                    break;
                }
            }
            while (grid[row, column] == '#');
        }
        
        // Provides menu navigation for players. This mirrors the navigation system in my app, using my index count to change colours.
        private int NavigateMenu(
            string title,
            string[] menuItems)
        {
            int selectedIndex = 0;
            ConsoleKey pressedKey;

            do
            {
                Console.Clear();
                Console.WriteLine();

                DrawTopBar(menuItems, selectedIndex);

                Console.WriteLine();
                Console.WriteLine(
                    $"{title}  (Use ← →, Enter to select)");
                Console.WriteLine();

                pressedKey = Console.ReadKey(intercept: true).Key;

                if (pressedKey == ConsoleKey.LeftArrow)
                {
                    selectedIndex =
                        (selectedIndex - 1 + menuItems.Length) %
                        menuItems.Length;
                }
                else if (pressedKey == ConsoleKey.RightArrow)
                {
                    selectedIndex =
                        (selectedIndex + 1) % menuItems.Length;
                }
                else if (pressedKey == ConsoleKey.Escape)
                {
                    return menuItems.Length - 1;
                }
            }
            while (pressedKey != ConsoleKey.Enter);

            return selectedIndex;
        }
        
        // This is gonna display the player's navigation menu. With the classic centred layout and the blue... selection thing? It creates a consistent design, yk. 
        private static void DrawTopBar(
            string[] menuItems,
            int selectedIndex)
        {
            var originalForeground = Console.ForegroundColor;
            const string separator = "   ";

            int totalLength = menuItems.Sum(item => item.Length);

            if (menuItems.Length > 1)
            {
                totalLength += separator.Length *
                               (menuItems.Length - 1);
            }

            int leftPadding = Console.WindowWidth > totalLength + 4
                ? Math.Max(2, (Console.WindowWidth - totalLength) / 2 - 1)
                : 2;

            Console.Write(new string(' ', leftPadding));

            for (int itemIndex = 0; itemIndex < menuItems.Length; itemIndex++)
            {
                Console.ForegroundColor = itemIndex == selectedIndex
                    ? ConsoleColor.Blue
                    : ConsoleColor.White;

                Console.Write(menuItems[itemIndex]);

                if (itemIndex < menuItems.Length - 1)
                {
                    Console.Write(separator);
                }
            }

            Console.ForegroundColor = originalForeground;
            Console.WriteLine();
        }

        // Provides reusable confirmation prompts. SO an example of this is 'Cancel Puzzle? Y/N' this method keeps all of these here to reduce any duplicated code, keeping the system maintainable bc we just need to update this part and not 1.5m different files. 
        private static bool Confirm(string message)
        {
            Console.WriteLine();
            Console.WriteLine(message);

            return Console.ReadKey(intercept: true).Key == ConsoleKey.Y;
        }

        // This is gonna pause the execution until the player presses the key. So, if you press escape or wna quit the crossword. You need a follow up key to confirm it. 
        private static void WaitForKey()
        {
            Console.WriteLine("Press any key to return...");
            Console.ReadKey(intercept: true);
        }
    }
}
                     

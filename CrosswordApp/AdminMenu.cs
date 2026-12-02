using CrosswordApp.Services;
using CrosswordApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CrosswordApp
{
    // The AdminMenu provides the administrator interface for creating crosswords,
    // viewing saved crosswords, and checking leaderboards.
    internal class AdminMenu
    {
        private readonly LoginService _loginService;
        private readonly LeaderboardService _leaderboard = new();

        public AdminMenu(LoginService loginService)
        {
            _loginService = loginService;
        }

        // Admins can perform multiple actions without restarting the application.
        public void Show()
        {
            var menuOptions = new[] { "Create Crossword", "List Published", "Logout" };

            while (true)
            {
                int selectedIndex = NavigateMenu("Admin Menu", menuOptions);

                if (selectedIndex == 0)
                {
                    Console.Clear();

                    // This opens the crossword creator so admins can build and publish crosswords.
                    var crosswordCreator = new CreateCrosswordMenu();
                    crosswordCreator.Show();
                }
                else if (selectedIndex == 1)
                {
                    Console.Clear();

                    // This displays existing crosswords from the JSON file.
                    ShowPublishedList();
                }
                else
                {
                    // Logout, obviously.
                    break;
                }
            }
        }

        // Loads and displays all available crossword puzzles from crosswords.json.
        private void ShowPublishedList()
        {
            // JSON keeps this lightweight and avoids creating a database just for this.
            var filePath = Path.Combine(AppContext.BaseDirectory, "crosswords.json");

            // If no file is found, the administrator gets contacted and then gets FIRED!
            if (!File.Exists(filePath))
            {
                Console.WriteLine("No crosswords found.");
                WaitForKey();
                return;
            }

                List<CrosswordPersist> crosswords;

            try
            {
                // Read the complete JSON file.
                var json = File.ReadAllText(filePath);

                // Convert the stored JSON into objects the application can use.
                crosswords = JsonSerializer.Deserialize<List<CrosswordPersist>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<CrosswordPersist>();
            }
            catch
            {
                // Invalid data should not randomly crash the application and ruin my day.
                Console.WriteLine("Failed to load crosswords.");
                WaitForKey();
                return;
            }

            Console.WriteLine("Published crosswords:");

            for (int crosswordIndex = 0; crosswordIndex < crosswords.Count; crosswordIndex++)
            {
                CrosswordPersist crossword = crosswords[crosswordIndex];

                Console.WriteLine(
                    $"{crosswordIndex + 1}. {crossword.Title}  " +
                    $"Difficulty: {crossword.Difficulty}  " +
                    $"Published: {crossword.Published}");
            }

            Console.WriteLine();
            Console.WriteLine("Enter number to view leaderboard for a crossword, or press Esc to return.");

            var key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Escape)
            {
                return;
            }

            if (int.TryParse(key.KeyChar.ToString(), out int selectedNumber) &&
                selectedNumber >= 1 &&
                selectedNumber <= crosswords.Count)
            {
                CrosswordPersist selectedCrossword = crosswords[selectedNumber - 1];
                ShowLeaderboardFor(selectedCrossword.Title);
            }
        }

        private void ShowLeaderboardFor(string crosswordTitle)
        {
            Console.Clear();
            Console.WriteLine($"Leaderboard - {crosswordTitle}");
            Console.WriteLine("------------------------------");

            var attempts = _leaderboard.GetTopForCrossword(crosswordTitle, 20);

            if (attempts.Count == 0)
            {
                Console.WriteLine("No attempts yet.");
            }
            else
            {
                for (int attemptIndex = 0; attemptIndex < attempts.Count; attemptIndex++)
                {
                    Attempt attempt = attempts[attemptIndex];

                    Console.WriteLine(
                        $"{attemptIndex + 1}. {attempt.Username} - " +
                        $"Score: {attempt.Score}  " +
                        $"Time: {attempt.DurationSeconds}s");
                }
            }

            Console.WriteLine();
            WaitForKey();
        }

        private int NavigateMenu(string title, string[] menuItems)
        {
            int selectedIndex = 0;
            ConsoleKey pressedKey;

            do
            {
                Console.Clear();
                Console.WriteLine();

                DrawTopBar(menuItems, selectedIndex);

                Console.WriteLine();
                Console.WriteLine($"{title}  (Use ← →, Enter to select)");
                Console.WriteLine();

                pressedKey = Console.ReadKey(intercept: true).Key;

                if (pressedKey == ConsoleKey.LeftArrow)
                {
                    selectedIndex = (selectedIndex - 1 + menuItems.Length) % menuItems.Length;
                }
                else if (pressedKey == ConsoleKey.RightArrow)
                {
                    selectedIndex = (selectedIndex + 1) % menuItems.Length;
                }
                else if (pressedKey == ConsoleKey.Escape)
                {
                    return menuItems.Length - 1;
                }
            }
            while (pressedKey != ConsoleKey.Enter);

            return selectedIndex;
        }

        private void DrawTopBar(string[] menuItems, int selectedIndex)
        {
            var originalForeground = Console.ForegroundColor;
            const string separator = "   ";

            int totalLength = 0;

            for (int itemIndex = 0; itemIndex < menuItems.Length; itemIndex++)
            {
                totalLength += menuItems[itemIndex].Length;

                if (itemIndex < menuItems.Length - 1)
                {
                    totalLength += separator.Length;
                }
            }

            int leftPadding = 2;

            if (Console.WindowWidth > totalLength + 4)
            {
                leftPadding = Math.Max(
                    2,
                    (Console.WindowWidth - totalLength) / 2 - 1);
            }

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

        private static void WaitForKey()
        {
            Console.WriteLine("Press any key to return...");
            Console.ReadKey(intercept: true);
        }
    }
}

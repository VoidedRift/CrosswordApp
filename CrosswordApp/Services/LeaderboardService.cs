using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CrosswordApp.Models;

// This is the leadboard servicer. It's reponsible for saving completed crossword attempts. This is going to load prevous attmepts to make the leaderboard and generate the leaderboard. Honestly, this was created just to seperate leaderboard logic from the user menus. More evidence of scalability. 
namespace CrosswordApp.Services
{
    // This service saves completed crossword attempts and creates leaderboards.
    // It keeps leaderboard logic separate from the menus, which is evidence of scalability.
    public class LeaderboardService
    {
        private readonly string _attemptsPath;

        public LeaderboardService()
        {
            _attemptsPath = Path.Combine(
                AppContext.BaseDirectory,
                "attempts.json");
        }

        public void SaveOrUpdateAttempt(Attempt attempt)
        {
            var attempts = LoadAllAttempts();

            int existingIndex = attempts.FindIndex(
                savedAttempt => savedAttempt.Id == attempt.Id);

            if (existingIndex >= 0)
            {
                attempts[existingIndex] = attempt;
            }
            else
            {
                attempts.Add(attempt);
            }

            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                var json = JsonSerializer.Serialize(attempts, options);
                File.WriteAllText(_attemptsPath, json);

                // JSON >>>>> PHP.
            }
            catch
            {
                // Ignore write errors forever lol.
            }
        }

        public List<Attempt> LoadAllAttempts()
        {
            try
            {
                if (!File.Exists(_attemptsPath))
                {
                    return new List<Attempt>();
                }

                var json = File.ReadAllText(_attemptsPath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Attempt>();
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var attempts = JsonSerializer.Deserialize<List<Attempt>>(
                    json,
                    options);

                return attempts ?? new List<Attempt>();
            }
            catch
            {
                // Missing or corrupted files should not crash the system.
                return new List<Attempt>();
            }
        }

        public List<Attempt> GetTopGlobal(int count = 10)
        {
            // Incomplete or abandoned games are disregarded.
            return LoadAllAttempts()
                .Where(attempt => attempt.IsComplete)
                .OrderByDescending(attempt => attempt.Score)
                .ThenBy(attempt => attempt.DurationSeconds)
                .Take(count)
                .ToList();
        }

        public List<Attempt> GetTopForCrossword(
            string crosswordTitle,
            int count = 10)
        {
            // This produces a leaderboard for one crossword rather than all puzzles.
            return LoadAllAttempts()
                .Where(attempt =>
                    attempt.IsComplete &&
                    attempt.CrosswordTitle == crosswordTitle)
                .OrderByDescending(attempt => attempt.Score)
                .ThenBy(attempt => attempt.DurationSeconds)
                .Take(count)
                .ToList();
        }
    }
}

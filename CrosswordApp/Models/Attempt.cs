using System;
using System.Collections.Generic;

namespace CrosswordApp.Models
{
// This is defining the class attempt so I can plug it into the leaderboard for the crosswords to complete my enhancement. I made it like this for modular code.
    public class Attempt
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Username { get; set; } = string.Empty;
        public string CrosswordTitle { get; set; } = string.Empty;
        public DateTime StartTimeUtc { get; set; }
        public DateTime? EndTimeUtc { get; set; }
        public int DurationSeconds { get; set; }
        public double Score { get; set; }
        public bool IsComplete { get; set; }

        // This could later store answers by entry index or entry ID.
        // Evidence of future scalability.
        public Dictionary<string, string> SubmittedAnswers { get; set; } = new();
    }
}

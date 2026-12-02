using System;

namespace CrosswordApp.Services
{
    public static class ScoreCalculator
    {
        // Score weights:
        // 40% difficulty, 30% time, and 30% correctness.
        // Maybe change later, user can js enter an unanswered crossword and get more marks than if they answer it in like 10 mins. 
        public static double CalculateScore(
            string difficulty,
            int durationSeconds,
            int correctCount,
            int totalEntries)
        {
            int difficultyWeight = difficulty?.ToLowerInvariant() switch
            {
                "medium" => 2,
                "hard" => 3,
                _ => 1
            };

            double difficultyNormalised = difficultyWeight / 3.0;

            // Faster completion produces a higher time score.
            const double maximumTimeSeconds = 300.0;
            double timeNormalised =
                1.0 - Math.Min(durationSeconds / maximumTimeSeconds, 1.0);

            double correctnessNormalised = totalEntries > 0
                ? (double)correctCount / totalEntries
                : 0.0;

            double finalNormalisedScore =
                (0.4 * difficultyNormalised) +
                (0.3 * timeNormalised) +
                (0.3 * correctnessNormalised);

            const double maximumPoints = 1000.0;

            return Math.Round(
                Math.Max(0, finalNormalisedScore * maximumPoints),
                2);
        }
    }
}

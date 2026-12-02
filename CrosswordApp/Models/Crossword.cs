using System;
using System.Collections.Generic;

namespace CrosswordApp.Models
{
    // This class stores the central crossword data and manages the grid.
    public class Crossword
    {
        public string Title { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public char[,] Grid { get; set; }
        public List<CrosswordEntry> Entries { get; set; }
        public string Difficulty { get; set; }

        // Without a constructor, no crossword object is created. So I HAD to make this.
        public Crossword(
            string title,
            int width,
            int height,
            string difficulty = "Easy")
        {
            Title = title;
            Width = width;
            Height = height;
            Difficulty = difficulty;
            Grid = new char[height, width];
            Entries = new List<CrosswordEntry>();

                for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    Grid[row, column] = ' ';
                }
            }
        }

        // Sets a character in a specific grid cell.
        // For example, SetCell(0, 0, 'A') sets the first cell to 'A'.
        public void SetCell(int row, int column, char character)
        {
            Grid[row, column] = character;
        }

        public char GetCell(int row, int column)
        {
            return Grid[row, column];
        }

        // Checks whether a word can be placed without going outside the grid
        // or conflicting with an existing letter.
        public bool CanPlaceWord(
            int row,
            int column,
            Direction direction,
            string word)
        {
            if (direction == Direction.Across)
            {
                if (column + word.Length > Width)
                {
                    return false;
                }

                for (int letterIndex = 0; letterIndex < word.Length; letterIndex++)
                {
                    char existingCharacter = Grid[row, column + letterIndex];

                    if (existingCharacter != ' ' &&
                        existingCharacter != word[letterIndex])
                    {
                        return false;
                    }
                }

                return true;
            }

            // Down.
            if (row + word.Length > Height)
            {
                return false;
            }

            for (int letterIndex = 0; letterIndex < word.Length; letterIndex++)
            {
                char existingCharacter = Grid[row + letterIndex, column];

                if (existingCharacter != ' ' &&
                    existingCharacter != word[letterIndex])
                {
                    return false;
                }
            }

            return true;
        }

        // Places a validated word into the crossword.
        // This method is called after CanPlaceWord returns true.
        public void PlaceWord(
            int row,
            int column,
            Direction direction,
            string word,
            string clue)
        {
            for (int letterIndex = 0; letterIndex < word.Length; letterIndex++)
            {
                if (direction == Direction.Across)
                {
                    Grid[row, column + letterIndex] = word[letterIndex];
                }
                else
                {
                    Grid[row + letterIndex, column] = word[letterIndex];
                }
            }

            Entries.Add(new CrosswordEntry
            {
                Row = row,
                Col = column,
                Direction = direction,
                Word = word,
                Clue = clue
            });
        }

        // Converts unused spaces into black squares so users know
        // which parts of the grid are not interactive.
        public void FinalizeGrid()
        {
            for (int row = 0; row < Height; row++)
            {
                for (int column = 0; column < Width; column++)
                {
                    if (Grid[row, column] == ' ')
                    {
                        Grid[row, column] = '#';
                    }
                }
            }
        }
    }

    // Represents one word and its clue inside the crossword.
    public class CrosswordEntry
    {
        public int Row { get; set; }
        public int Col { get; set; }
        public Direction Direction { get; set; }
        public string Word { get; set; } = string.Empty;
        public string Clue { get; set; } = string.Empty;
    }

    public enum Direction
    {
        Across,
        Down
    }
}

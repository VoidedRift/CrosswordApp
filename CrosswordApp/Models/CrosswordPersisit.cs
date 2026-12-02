using System;
using System.Collections.Generic;

namespace CrosswordApp.Models
{
    // Used to store crossword data in JSON so it persists and sticks around.
    public class CrosswordPersist
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public int Width { get; set; }
        public int Height { get; set; }
        public string Difficulty { get; set; } = "Easy";
        public string[] Grid { get; set; } = Array.Empty<string>();
        public List<CrosswordEntry> Entries { get; set; } = new();
        public bool Published { get; set; }
    }
}

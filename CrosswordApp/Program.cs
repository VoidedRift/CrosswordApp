using CrosswordApp.Models;
using CrosswordApp.Enums;
using CrosswordApp.Services;
using System;

namespace CrosswordApp
{
    // This is a helper. Theres no entry point because I had some issues in earlier tests, where I had like 3 entry points. Never again lad, never again.
    class Program
    {
        public static void Main(string[] args)
        {
            Run();
        }

        public static void Run()
        {
            // This is going to create an instance of loginservice, calling users.json. This allows users to log onto the system.
            var loginService = new LoginService();

            // This is part of the first task, just creating the menu and calling the menu bar. 
            var menu = new Menu(loginService);
            menu.ShowMain();
        }
    }
}

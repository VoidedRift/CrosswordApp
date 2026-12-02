using System;
using CrosswordApp.Services;
using CrosswordApp.Enums;

namespace CrosswordApp/
{
    // Menu acts as a main navigation controller for the solution. It's going to be responsible for user authentication, registering that user and then directing users to their menu based on role numbers (0, 1). This is the entry point for the system. 
    // Class was created to centralise the system, actively linking the entire thing together. By seperating the menu's logic from other functionality, the system is more modular but also easier to scale and maintain. 
    internal class Menu
{
    // This method stores a reference to the authentication system, .loginservice. The menu relies on this link to register a new account, validate logins and manage user sessions. Using this dedicated service would prevent authentication logic from being duplicated in the code, better off to let the loginservice handle it; making the system more maintainable, with only one poi. 
    private readonly LoginService _loginService;

    // This is going to initialise the menu system. As a constructor, it recives and existing LoginService instance when the menu is created. I used some dependency injection here, again for maintenance reasons to make sure this stays in one spot. Keeping the system consistent without having to create a new loginservice object or instance in the code. 
    public Menu(LoginService loginService)
    {
        _loginService = loginService;
    }

    // This is the primary menu. The first one that is displayeds after the program launches.
    public void ShowMain()
    {
        Console.Clear();

        // Menu options. User can login to account, register new account or quit. 
        var menuOptions = new[] { "Login", "Register", "Quit" };

        // Quick while loop so the menu remains open until user explicitly chooses to quit application. 
        while (true)
        {
            int selectedIndex = NavigateMenu("Main Menu", menuOptions);

            // This IF loop is really cool imo. It tracks the index that you are on, and routes you to that menu!
            // The showloggedinmenu begins the user auth process, routing user into the system if it suceeds.
            // The showregistermenu allows the user to create a new account, and then returns them to the main menu.
            if (selectedIndex == 0)
            {
                ShowLoggedInMenu();
            }
            else if (selectedIndex == 1)
            {
                ShowRegisterMenu();
            }
            else
            {
                // Quit option.
                Console.Clear();
                Console.WriteLine("Exiting...");
                break;
            }
        }
    }

    // This handles the post-login navigation. So, once a user sucessfully authenticates, this method is gonna decide which interface should be displayed based on the user's role, found in Role.cs.
    private void ShowLoggedInMenu()
    {
        // This calls the login screen, attempting authentication. 
        var loginResult = ShowLoginMenu();

        // If user has invalid credentials, user returns to main menu. This prevents unauthorised access, promoting secruity
        if (!loginResult.success)
        {
            return;
        }

        // Authenticated admins are sent to admin menu. Providing access to crossword and leaderboard management. 
        if (loginResult.role == Role.Admin)
        {
            var adminMenu = new AdminMenu(_loginService);
            adminMenu.Show();
        }
        // Authenticated players are sent to user menu. Providing access to playing crosswords and viewing leaderboards.
        else
        {
            var userMenu = new UserMenu(_loginService);
            userMenu.Show();
        }
    }
    // This method handles the login process. It prompts the user for credentials, validates them using the LoginService, and returns a tuple indicating success and the user's role. If login fails, it provides feedback and returns to the main menu.
    private (bool success, Role role) ShowLoginMenu()
    {
        //  More login options.
        var loginOptions = new[] { "Enter credentials", "Back" };
        int selectedIndex = NavigateMenu("Login", loginOptions);

        // Again, the goated index if loop. :pray:
        if (selectedIndex != 0)
        {
            return (false, default);
        }

        Console.Clear();

        // Username collection.
        Console.Write("Username: ");
        string username = Console.ReadLine() ?? string.Empty;

        // Password collection.
        Console.Write("Password: ");
        string password = Console.ReadLine() ?? string.Empty;

        // If loop to validate user. Passes subbed credentials to loginservice. Service crosschecks users.json to verify if username exists, password is correct and if the stored hash matches password. If all checks pass, user is authenticated and granted access to the system. If any check fails, user is denied access and returned to main menu.
        if (_loginService.ValidateUser(username, password, out Role role))
        {
            // If login is successful, user is informed of their role and prompted to continue. This provides feedback and confirmation of successful authentication.
            Console.WriteLine($"\nLogin successful. Role: {role}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(intercept: true);

            return (true, role);
        }

        // If login fails, user is informed of invalid credentials and prompted to return to main menu. This feedback helps users understand why they were denied access.
        Console.WriteLine("\nInvalid username or password.");
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey(intercept: true);

        return (false, default);
    }

    // Handles account creation. Method is gonna collect registration information from user and pass it to authentication service. 
    private void ShowRegisterMenu()
    {
        Console.Clear();
        Console.WriteLine("Register new account");
        Console.WriteLine("--------------------");

        // Username collection.
        Console.Write("Username: ");
        string username = Console.ReadLine() ?? string.Empty;

        // Password collection. 
        Console.Write("Password: ");
        string password = Console.ReadLine() ?? string.Empty;

        // Role selection. Remove in final version. 
        Console.WriteLine();
        Console.WriteLine("Select role: 0 = Player, 1 = Admin");
        Console.Write("Role (0/1): ");

        // Role assignment, see role.cs for more stuff. Assigns either admin or player. 
        string roleInput = Console.ReadLine() ?? "0";
        Role role = roleInput.Trim() == "1"
            ? Role.Admin
            : Role.Player;

        // Registration request. Attempt to create account. Service is used for authetnication, duplicate account checking, password hashing and file storage. 
        bool registered = _loginService.Register(
            username,
            password,
            role,
            out string error);

        // Registration sucessful, this confirms the account was sucessfully created and saved to users.json. 
        if (registered)
        {
            Console.WriteLine(
                "\nRegistration successful. Credentials saved to users.json.");
        }
        // Registration failed. This is gonna inform the user via validation error returned by authentication system. 
        else
        {
            Console.WriteLine($"\nRegistration failed: {error}");
        }

        Console.WriteLine("Press any key to return to main menu...");
        Console.ReadKey(intercept: true);
    }

    // Horizontal top-bar menu navigable with Left/Right arrows.
    // Selected item is blue, and Enter selects it.
    // Escape acts like Back when Back exists.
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

            // Error message for no confusion with user. 
            if (!_loginService.UsersLoaded)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(
                    "Warning: Unable to load registered user list. " +
                    "Default credentials will be used.");
                Console.ResetColor();
            }

            // Most proud I've been at programming. My IF LOOP.

            // So, this is the main menu navigation, and it's going to displauy the title of the menu and an instruction. Pay attention to the arrow keys. 
            Console.WriteLine();
            Console.WriteLine(
                $"{title}  " +
                "(Use ← → keys to navigate, Enter to select, Esc to cancel)");
            Console.WriteLine();

            // This is the keypress detection. It's based on user input and records what key is pressed. Without this, the IF loop wouldn't work. 
            pressedKey = Console.ReadKey(intercept: true).Key;

            if (pressedKey == ConsoleKey.LeftArrow)
            {
                // The selectedIndex is 0, set to the first index. Login. If you press the left arrow key, the selectedIndex will decrement by 1. This means it will loop from 0 -> 2. 2 representing quit. This allows for circular navigation, which is a common feature in menu systems and a preference of mine. It uses this by drawing from the menuItems list, checking by length. 
                selectedIndex =
                    (selectedIndex - 1 + menuItems.Length) % menuItems.Length;
            }
            else if (pressedKey == ConsoleKey.RightArrow)
            {
                // Likewise, if the user presses the right arrow key, the selectedIndex will increment by 1. This means it will loop from 2 -> 0.
                selectedIndex =
                    (selectedIndex + 1) % menuItems.Length;
            }
            else if (pressedKey == ConsoleKey.Escape)
            // If you press the escape key, the menu will check the back option in the array. So, the console with quit / close. 
            {
                int backIndex = Array.IndexOf(menuItems, "Back");
                return backIndex >= 0
                    ? backIndex
                    : menuItems.Length - 1;
            }
        }
        // Execute command by pressing enter. Returns selected index. 
        while (pressedKey != ConsoleKey.Enter);

        return selectedIndex;
    }
    // This draws the top bar of the menu, highlighting the selected item in blue. It calculates the total length of the menu items and centers them in the console window. The method restores the original console colors after drawing.
    private static void DrawTopBar(
        string[] menuItems,
        int selectedIndex)
    {
        var originalForeground = Console.ForegroundColor;
        var originalBackground = Console.BackgroundColor;
        const string separator = "   ";

        int totalLength = menuItems.Sum(item => item.Length);

        if (menuItems.Length > 1)
        {
            totalLength += separator.Length * (menuItems.Length - 1);
        }

        int leftPadding = Console.WindowWidth > totalLength + 4
            ? Math.Max(2, (Console.WindowWidth - totalLength) / 2 - 1)
            : 2;

        Console.Write(new string(' ', leftPadding));

        for (int itemIndex = 0; itemIndex < menuItems.Length; itemIndex++)
        {
            // changes the text of the item to blue if its the selected index, otherwise it remains white. This is a key visual clue to indicate to the user which menu item is selected. It enhances the user experience by allowing users to know what item they are currently selecting. 
            Console.ForegroundColor = itemIndex == selectedIndex
                ? ConsoleColor.Blue
                : ConsoleColor.White;

            // Seperares items. 
            Console.Write(menuItems[itemIndex]);

            if (itemIndex < menuItems.Length - 1)
            {
                Console.Write(separator);
            }
        }

        Console.ForegroundColor = originalForeground;
        Console.BackgroundColor = originalBackground;
        Console.WriteLine();
        }
    }
}
CrosswordApp

- Project Overview

CrosswordApp is a .NET 8 console application for creating, publishing, playing and scoring crosswords.
It provides separate player and administrator user experiences, persistence using JSON, password authentication using PBKDF2 hashing and leaderboard support.

- Requirements

- .NET 8 SDK
- Windows, macOS, or Linux terminal capable of handling console key input
- A terminal window wide enough to display the crossword grid
- Visual Studio 2022, or the .NET CLI

- How to Run

- Visual Studio 2022

1. Open `CrosswordApp.sln` in Visual Studio 2022, if the solution file is present.
2. Set the `CrosswordApp` project as the startup project.
3. Build the project with __Build > Build Solution__.
4. Run without debugging using __Debug > Start Without Debugging__ or press `Ctrl+F5`.

- .NET CLI

From the directory containing `CrosswordApp.csproj`, run:

dotnet restore
dotnet build
dotnet run

The program starts in the main menu. Use the Left and Right arrow keys to select an option, `Enter` to choose it, `Esc` to go back or cancel where supported.

- Accounts

On the first run, the application creates these accounts if no user data exists:

| Username | Password | Role |
| --- | --- | --- |
| `player1` | `player1` | Player |
| `admin1` | `admin1` | Admin |

User.json, Crossword.json and Attempts.Json are created in the output directory. Either create them or use the files provided in the submission.

- What do do as users:

- Player

1. Log in using a player account.
2. Select an available (published) crossword.
3. Navigate the grid and enter letters.
4. Submit the crossword to calculate the result.
5. View leaderboard results where available.

During play, letters are entered using the keyboard. `Backspace` removes a character, the arrow keys move through 'valid' cells, `Enter` submits, `Esc` cancels or returns.

- Administrator

1. Log in using an administrator account.
2. Select 'Create Crossword' to define a grid, clues, answers, and difficulty.
3. Publish the crossword.
4. Select 'List Published' to view saved puzzles.
5. Select a crossword to view its leaderboard.
6. Select 'Logout' to return to the main menu.

- Data and Persistence

The application stores JSON files in the application base/output directory, normally under `bin/Debug/net8.0/` or `bin/Release/net8.0/`: they were in this location for me: C:\Users\username\source\repos\CrosswordApp\CrosswordApp\bin\Debug\net8.0

- `users.json`
- `crosswords.json`
- `attempts.json`

These files are created or updated while the program runs. To reset the application to its initial state, close the program and delete the generated JSON files from the output directory, then run it again. Do not delete source-controlled seed or fixture files unless instructed. IF they are not created on the start of the program, create them yourself. 

Passwords are not stored as plain text. The application uses a random salt and PBKDF2 with SHA-256 to derive the stored password hash. Have a look for yourself. 

- Project Structure

- `Program.cs` — Entry point.
- `Menu.cs` — main navigation, login / registration.
- `AdminMenu.cs` — administrator navigation and published crossword / leaderboard access.
- `UserMenu.cs` — player crossword selection, gameplay, submission + feedback.
- `CreateCrosswordMenu.cs` — crossword creation and resultant publication
- `Services/LoginService.cs` — registration, authentication roles, and user persistence / storage.
- `Services/LeaderboardService.cs` — attempt persistence and leaderboard queries.
- `Models/` — users, crosswords, entries, persist data and attempts.
- `Enums/` — roles and crossword directions.
- `CrosswordApp.csproj` — .NET 8 executable project configuration.

- Testing a Complete Demonstration (Guide)

1. Start the application.
2. Log in as `admin1` / `admin1`.
3. Create and publish a small crossword, for example a `3 x 3` or `5 x 5` puzzle.
4. Log out.
5. Log in as `player1` / `player1`.
6. Open the published crossword, enter answers, and submit it.
7. Log out and log in as `admin1` again.
8. Open the published crossword's leaderboard and verify that the attempt is listed.
9. Close and restart the program, then confirm that the users, crossword, and attempt remain available.

- Known Limitations and Examiner Notes

- This is a local console application; it does not use a web interface, hosted database or network service.
- JSON files are stored beside the built application rather than in a central database.
- The current registration screen allows the registering user to select `Player` or `Admin`; this is suitable for demonstration but would require authorization controls in a production application. This is just for demonstration, again. 
- The default demonstration credentials are intentionally simple and must not be used for real accounts. Do not use password as your password. 
- Console resizing or terminals with limited key-input support may affect menu display or navigation.
- Existing JSON files can affect the initial state of a demonstration. Delete the generated files from the active build output directory to start with a clean dataset. Make your own if they keep breaking.
- PBKDF2/SHA-256 password hashing with per-user salts

This revised README maintains the original structure while enhancing clarity and coherence, ensuring that users can easily understand and navigate the documentation.

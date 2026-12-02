Here's the improved `README.md` file for the CrosswordApp project, incorporating the new content while maintaining the existing structure and information:

# CrosswordApp

## Project Overview

CrosswordApp is a .NET 8 console application for creating, publishing, playing, and scoring crossword puzzles. It provides separate player and administrator workflows, file-based persistence using JSON, password authentication using PBKDF2 hashing, and leaderboard support.

## Requirements

- .NET 8 SDK
- Windows, macOS, or Linux terminal capable of handling console key input
- A terminal window wide enough to display the crossword grid
- Visual Studio 2022, or the .NET CLI

No external NuGet packages or database server are required.

## How to Run

### Visual Studio 2022

1. Open `CrosswordApp.sln` in Visual Studio 2022, if the solution file is present.
2. Set the `CrosswordApp` project as the startup project.
3. Build the project with __Build > Build Solution__.
4. Run without debugging using __Debug > Start Without Debugging__ or press `Ctrl+F5`.

### .NET CLI

From the directory containing `CrosswordApp.csproj`, run:

dotnet restore
dotnet build
dotnet run

The program starts in the main menu. Use the Left and Right arrow keys to select an option, `Enter` to choose it, and `Esc` to go back or cancel where supported.

## Default Accounts

On the first run, the application creates these accounts if no user data exists:

| Username | Password | Role |
| --- | --- | --- |
| `player1` | `player1` | Player |
| `admin1` | `admin1` | Admin |

These are demonstration accounts only and should be changed or removed before production use.

## Main Workflows

### Player

1. Log in using a player account.
2. Select an available published crossword.
3. Navigate the grid and enter letters.
4. Submit the crossword to calculate the result.
5. View leaderboard results where available.

During play, letters are entered using the keyboard. `Backspace` removes a character, the arrow keys move through valid cells, `Enter` submits, and `Esc` cancels or returns where supported. The exact prompt shown by the application is authoritative for the current screen.

### Administrator

1. Log in using an administrator account.
2. Select **Create Crossword** to define a grid, clues, answers, and difficulty.
3. Publish the crossword.
4. Select **List Published** to view saved puzzles.
5. Select a crossword to view its leaderboard.
6. Select **Logout** to return to the main menu.

## Data and Persistence

The application stores JSON files in the application base/output directory, normally under `bin/Debug/net8.0/` or `bin/Release/net8.0/`:

- `users.json` — registered users, roles, password hashes, and salts.
- `crosswords.json` — published crossword definitions.
- `attempts.json` — player attempts, scores, durations, completion state, and submitted answers.

These files are created or updated while the program runs. To reset the application to its initial state, close the program and delete the generated JSON files from the output directory, then run it again. Do not delete source-controlled seed or fixture files unless instructed.

Passwords are not stored as plain text. The application uses a random salt and PBKDF2 with SHA-256 to derive the stored password hash.

## Project Structure

- `Program.cs` — application entry point.
- `Menu.cs` — main navigation, login, and registration.
- `AdminMenu.cs` — administrator navigation and published crossword/leaderboard access.
- `UserMenu.cs` — player crossword selection, gameplay, submission, and results.
- `CreateCrosswordMenu.cs` — crossword construction and publishing.
- `Services/LoginService.cs` — registration, authentication, role state, and user persistence.
- `Services/LeaderboardService.cs` — attempt persistence and leaderboard queries.
- `Models/` — users, crosswords, entries, persisted crossword data, and attempts.
- `Enums/` — roles and crossword directions.
- `CrosswordApp.csproj` — .NET 8 executable project configuration.

## Assessment Checklist

An examiner can verify the following:

- The project targets `net8.0` and builds without external services.
- The application launches to a navigable console main menu.
- Player and administrator roles lead to different menus.
- A new user can be registered and duplicate usernames are rejected.
- User login validates credentials and preserves the assigned role.
- Passwords are persisted as salted PBKDF2 hashes rather than plain text.
- An administrator can create and publish a crossword containing clues and answers.
- A player can open a published crossword, enter letters, and submit an attempt.
- Scores and completion details are persisted and displayed through the leaderboard.
- Restarting the program retains data stored in the JSON files.

## Testing a Complete Demonstration

1. Start the application.
2. Log in as `admin1` / `admin1`.
3. Create and publish a small crossword, for example a `3 x 3` or `5 x 5` puzzle.
4. Log out.
5. Log in as `player1` / `player1`.
6. Open the published crossword, enter answers, and submit it.
7. Log out and log in as `admin1` again.
8. Open the published crossword's leaderboard and verify that the attempt is listed.
9. Close and restart the program, then confirm that the users, crossword, and attempt remain available.

## Known Limitations and Examiner Notes

- This is a local console application; it does not use a web interface, hosted database, or network service.
- JSON files are stored beside the built application rather than in a central database.
- The current registration screen allows the registrant to select `Player` or `Admin`; this is suitable for demonstration but would require authorization controls in a production application.
- The default demonstration credentials are intentionally simple and must not be used for real accounts.
- Console resizing or terminals with limited key-input support may affect menu display or navigation.
- Existing JSON files can affect the initial state of a demonstration. Delete the generated files from the active build output directory to start with a clean dataset.

## Technology Summary

- C#
- .NET 8
- Console application
- Nullable reference types and implicit usings enabled
- JSON file persistence with `System.Text.Json`
- PBKDF2/SHA-256 password hashing with per-user salts

This revised README maintains the original structure while enhancing clarity and coherence, ensuring that users can easily understand and navigate the documentation.
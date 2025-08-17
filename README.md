# PomodoroApp

PomodoroApp is a web application designed to increase focus and productivity using the Pomodoro Technique. Users can start Pomodoro sessions, add tasks, and track completed sessions.

## Features
- Start and pause Pomodoro sessions
- Add, edit, and delete tasks
- Track completed sessions and tasks
- Modern and user-friendly interface

## Installation
1. Clone this project:
   ```bash
   git clone <repo-url>
   ```
2. Navigate to the project directory:
   ```bash
   cd PomodoroApp
   ```
3. Install dependencies and create the database:
   ```bash
   dotnet restore
   dotnet ef database update
   ```
4. Run the application:
   ```bash
   dotnet run
   ```

## Usage
- You can start a Pomodoro session from the home page.
- Add, edit, or delete tasks from the Tasks section.
- Your sessions and tasks are saved automatically.

## Contributing
Contributions are welcome! Please open a pull request or create an issue.

## License
This project is licensed under the MIT License.

# Hangman

A polished Hangman game built with **C#** and **WPF .NET Core**, strictly following the **MVVM (Model-View-ViewModel)** architectural pattern. The project focuses on clean code principles, dependency injection (constructor-based), and session persistence using JSON serialization.

The application features a complete user management system, category-based word selection, and a persistent save/load engine, all wrapped in a custom-styled "chalkboard" graphical interface.

---

## Demo



https://github.com/user-attachments/assets/a8dc6dab-eb2d-44d3-bcc9-8360e9adc514



---

## Key Features

- **User Management System**: create, select, or delete users. Each user has a unique profile image (avatar) and persistent statistics.
- **Advanced Game Logic**: 
    - 30-second timer per round.
    - Progressive difficulty: win 3 levels consecutively to win the game.
    - Lives system represented by interactive heart icons.
    - Dynamic hangman visual progression (6 stages).
- **Category System**: Play with specific categories (Hobbies, Magic, Space etc) or "All Categories" combined.
- **Save & Resume**: Save any game session and resume it later. Each user can only access their own saved games.
- **Global Statistics**: View a leaderboard filtered by category, showing games played and won for all registered users.
- **Classic UI/UX**: Custom control templates, chalkboard-style buttons, and keyboard shortcut support for guessing letters.

---

## Project Structure

```
WPF-MVVM-Hangman/
├── Models/                 # Pure data objects and business logic
│ ├── User.cs               # User profile and stats management
│ ├── GameLogic.cs          # Core Hangman rules (guessing, win/loss)
│ ├── GameState.cs          # Data Transfer Object for saves
│ └── ...
├── ViewModels/             # UI Logic and state (Decoupled from View)
│ ├── BaseViewModel.cs      # INotifyPropertyChanged implementation
│ ├── MainViewModel.cs      # Application orchestrator (Navigation)
│ ├── GameViewModel.cs      # Session management and timer logic
│ └── ...
├── Views/                  # XAML UI Definitions
│ ├── StartView.xaml        # Landing page
│ ├── GameView.xaml         # Main gameplay area
│ └── ...
├── Services/               # Infrastructure and persistence
│ ├── UserService.cs        # User JSON I/O
│ ├── WordService.cs        # Word repository and category parsing
│ ├── GamePersistence.cs    # Save/Load engine
│ └── ...
├── Commands/               # RelayCommand implementations
├── Converters/             # WPF IValueConverters for dynamic UI data transformation
├── Resources/              # Assets and Styles
│ ├── Images/               # Avatars, backgrounds, and hangman stages
│ ├── Styles/               # XAML Resource Dictionaries (Button, ListBox, etc.)
│ ├── Data/                 # Seed user data, and categorized word dictionaries (JSON)
│ └── ...
└── Hangman.sln            # Visual Studio Solution
```

---

## Architecture & Logic

### MVVM Pattern
The project implements a **ViewModel-First navigation** approach. The `MainViewModel` acts as a router, switching the `CurrentViewModel` property to different views, which are then rendered via `DataTemplates`. There is **zero code-behind** in the Views for business logic.

### Persistence Layer
All data is persisted in the `%AppData%/Local/HangmanGame` directory using `System.Text.Json`:
- `users.json`: Stores user profiles, avatar paths, and category statistics.
- `Saves/{username}_saves.json`: Stores serialized `GameState` objects including the masked word, remaining time, and guessed letters.

### Game Rules Engine
- **Round Timer**: Managed via `DispatcherTimer` with event callbacks to the ViewModel.
- **Level Progression**: If a player loses a level, the consecutive win counter resets to 0, but total statistics remain updated.
- **Resource Management**: Images are referenced using **relative paths** to ensure portability across different installation environments.

---

## Tech Stack

- **Language:** C#
- **Framework:** .NET 8 / WPF
- **Architecture:** MVVM
- **Data Format:** JSON (Serialization/Deserialization)
- **Styling:** XAML Resource Dictionaries & Control Templates

---

## How to Run

### Prerequisites
- **Visual Studio 2022**
- **.NET 8 SDK**

### Installation

1. Clone the repository:
```bash
https://github.com/MariaStoica23/Hangman.git
```
2. Open `Hangman.sln` in Visual Studio 2022
3. Restore NuGet packages
4. Press F5 to build and run the application.

---

## Author

> Project developed by Stoica Anna Maria.

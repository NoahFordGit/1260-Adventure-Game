# 1260 Adventure Game

A console-based adventure game developed in **C#** as a freshman-year project for **CSCI 1260: Object-Oriented Programming**.

## Project Scope

The project is a small RPG-style adventure focused on applying object-oriented programming concepts to an interactive game.

The player explores a maze, encounters monsters, manages items, and participates in turn-based combat. The game is built from multiple systems that work together to create the overall gameplay experience.

### Core Features

* Maze-based exploration
* Player character and character classes
* Turn-based combat system
* Multiple monster types with different difficulty levels
* Consumable items and upgrades
* Health and weapon progression
* Interfaces and inheritance for shared game functionality

### Game Systems

* **Character System** - Handles the player and character-specific functionality.
* **Combat System** - Manages turn-based encounters between the player and monsters.
* **Monster System** - Includes multiple enemies separated into easy, medium, and hard difficulty levels.
* **Item System** - Includes health potions, health upgrades, weapon upgrades, traps, and flashbombs.
* **Maze System** - Provides the exploration environment and manages the maze and its individual tiles.

## Technologies

* C#
* .NET 8
* Visual Studio

## Object-Oriented Programming

The project was designed to practice and demonstrate several core OOP concepts, including:

* Classes and objects
* Interfaces
* Inheritance
* Encapsulation
* Polymorphism
* Composition
* Separation of responsibilities

## Running the Project

### Requirements

* .NET 8 SDK
* Visual Studio or another compatible C# development environment

### Using .NET CLI

Clone the repository:

```bash
git clone https://github.com/NoahFordGit/1260-Adventure-Game.git
cd 1260-Adventure-Game
```

Run the project:

```bash
dotnet run
```

You can also open the `.sln` file in Visual Studio and run the project from there.

## Testing and CI

This project was later updated for **CSCI 4250: Software Engineering 1** to add unit tests and a continuous integration pipeline.

* **Unit tests:** An xUnit test project in `Tests/` covers player stats, health potions, and upgrades.
* **CI pipeline:** A GitHub Actions workflow (`.github/workflows/dotnet.yml`) builds the solution and runs the tests on every push and pull request to `main`.

Run the tests locally:

```bash
dotnet test "1260 Adventure Game.sln"
```

## Project Context

This project was created during my freshman year of college as part of my CSCI 1260 coursework. Its primary purpose was to apply object-oriented programming principles while developing a larger program composed of multiple interacting systems.

It represents an early project in my progression as a software developer and demonstrates my experience with C#, object-oriented design, and building interactive programs.

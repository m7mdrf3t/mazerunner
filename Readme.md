# Text Maze Runner

## Overview of the Game
Text Maze Runner is a simple console-based maze game built in C# (.NET). The player, represented by '@', must navigate through a maze of walls ('#') to reach the goal ('X'). The project demonstrates clean, object-oriented design principles.

## Controls
Use either the **WASD** keys or the **Arrow Keys** to move the player character.
- **W / Up Arrow**: Move Up
- **S / Down Arrow**: Move Down
- **A / Left Arrow**: Move Left
- **D / Right Arrow**: Move Right

## [cite_start]Level/Map Format Description [cite: 18]
Each map is a `.txt` file representing a 2D grid. The following characters are used:
- `#`: A wall. The player cannot move through walls.
- `.`: A walkable path.
- `@`: The player's starting position.
- `X`: The goal. Reaching this tile wins the level.

## How to Add or Edit Levels [cite: 19]
1.  Create a new `.txt` file in the `/Maps` directory (e.g., `level3.txt`).
2.  Design your level using the characters described above.
3.  **Important**: Ensure your map is a perfect rectangle (all lines have the same length) and contains exactly one `@` and one `X`.
4.  Open `Program.cs` and add the path to your new file in the `levels` array:
    ```csharp
    string[] levels = { "Maps/level1.txt", "Maps/level2.txt", "Maps/level3.txt" };
    ```

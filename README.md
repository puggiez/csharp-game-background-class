# C# 2D Game Background Class

A C# class that is built with MonoGame to represent a 2D scene or room. It stores the texture, manages original and scaled screen bounds, and also tracks both static and moving NPCs in a tile-based grid.

## Key Concepts
- **2D Arrays (`Npc[,]`):** Stores static and moving npcs on a `32x24` tile grid for fast spatial lookups.
- **Lists (`List<T>`):** Maintains lists of active NPCs for iterating during update and render loops.
- **Object-Oriented Constructor:** Sets up all bounding rectangles and entity lists cleanly when a new background is created.
- **Resolution Scaling:** Separates base `Rectangle` dimensions from `ScaledRec` bounds to support dynamic window resizing.

## Usage
Use a loaded `Texture2D` and a `Rectangle` into the constructor when initializing a new level or room:

```csharp
Background room = new Background(roomTexture, new Rectangle(0, 0, 1280, 720));

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

// Represents a 2D game scene/room and tracks entities in a grid
public class Background
{
    // Visual texture and screen bounds (original and also scaled)
    public Texture2D Texture;
    public Rectangle Rec;
    public Rectangle ScaledRec;

    // 2D grid arrays (32x24 tiles) for fast indexing and lookup
    public Npc[,] npcs;
    public movingNpc[,] movingNpcs;

    // Lists for iterating through active entities each frame on loops
    public List<Npc> npcList;
    public List<movingNpc> movingNpcList;

    // Constructor initializes the background bounds and empty entity lists
    public Background(Texture2D texture, Rectangle rec)
    {
        Texture = texture;
        Rec = rec;
        ScaledRec = rec;

        npcList = new List<Npc>();
        npcs = new Npc[32, 24];
        
        movingNpcList = new List<movingNpc>();
        movingNpcs = new movingNpc[32, 24];
    }
}

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class Background
{
    public Texture2D Texture;
    public Rectangle Rec;
    public Rectangle ScaledRec;

    public Npc[,] npcs;
    
    public movingNpc[,] movingNpcs;

    public List<Npc> npcList;
    public List<movingNpc> movingNpcList;

    public Background(Texture2D texture, Rectangle rec)
    {
        Texture = texture;
        Rec = rec;
        ScaledRec = rec;

        npcList = new List<Npc>();
        npcs = new Npc[32,24];
        
        movingNpcList = new List<movingNpc>();
        movingNpcs = new movingNpc[32,24];
    }
}

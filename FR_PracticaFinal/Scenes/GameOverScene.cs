using FR_PracticaFinal.Interfaces;
using Raylib_cs;

namespace FR_PracticaFinal.Scenes;

public class GameOverScene : IScene
{
    public void Init()
    {
        
    }

    public void Update()
    {
        
    }

    public void Draw()
    {
        Raylib.DrawText("You Lose!", Raylib.GetScreenWidth() / 2, Raylib.GetScreenHeight(), 20, Color.Red);
    }
}
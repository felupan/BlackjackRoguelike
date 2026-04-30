using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.UIStates;

public class GameOverUI : IUIState
{
    public void Draw(IScene scene)
    {
        if (scene is not GameOverScene goScene)
            throw new Exception("GameOverUI requires a GameOverScene");
        
        Raylib.DrawText("YOU LOSE!", Game.ScreenWidth/2 - 250, Game.ScreenHeight/2 - 50, 100, Color.Red);
    }

    public void Enter(IScene scene)
    {
        
    }

    public void Exit(IScene scene)
    {
        
    }
}
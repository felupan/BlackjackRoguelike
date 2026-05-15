using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Managers;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.UIStates;

public class GameOverUI : IUIState
{
    public void Draw(IScene scene)
    {
        if (scene is not GameOverScene goScene)
            throw new Exception("GameOverUI requires a GameOverScene");
        Raylib.DrawTexture(TextureManager.Instance.BackgroundImage, 0, 3, Color.White);
        UIDrawer.DrawSelectionOverlay();
        DrawStats();
    }

    public void Enter(IScene scene)
    {
        
    }

    public void Exit(IScene scene)
    {
        
    }

    private void DrawStats()
    {
        string title = "You Lose!";
        int titleSize = 70;
        int centerX = Raylib.GetScreenWidth() / 2;
        UIDrawer.DrawTextWithOutline(title, centerX - Raylib.MeasureText(title, titleSize) / 2, 200, titleSize, 2, Color.Black, Color.Red);

        string score = $"Ante: {Game.Instance.GameScore}";
        UIDrawer.DrawTextWithOutline(score, centerX - Raylib.MeasureText(score, 40) / 2, 300, 40, 2, Color.Black, Color.Yellow);
    }
}
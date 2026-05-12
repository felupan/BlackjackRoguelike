using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Managers;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.UIStates;

public class NewDealerUI : IUIState
{
    private NewDealer currentScene;
    public void Enter(IScene scene)
    {
        if (scene is not NewDealer newDealer)
            throw new Exception("NewDealerUI requires a NewDealer scene");
        currentScene = newDealer;
    }

    public void Exit(IScene scene)
    {
        
    }
    
    public void Draw(IScene scene)
    {
        Raylib.DrawTexture(TextureManager.Instance.BackgroundImage, 0, 3, Color.White);
        UIDrawer.DrawSelectionOverlay();
        DrawNewDealer();
    }
    
    private void DrawNewDealer()
    {
        string title = "New Dealer Approaching";
        int titleFontSize = 70;
        int centerX = Raylib.GetScreenWidth() / 2;
        UIDrawer.DrawTextWithOutline(title, centerX - Raylib.MeasureText(title, titleFontSize), 300, titleFontSize, 2, Color.Black, Color.White);
        
        
    }
}
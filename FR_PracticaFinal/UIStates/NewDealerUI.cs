using FR_PracticaFinal.Cards.EffectCards;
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
        Raylib.BeginDrawing();
        Raylib.DrawTexture(TextureManager.Instance.BackgroundImage, 0, 3, Color.White);
        UIDrawer.DrawSelectionOverlay();
        DrawNewDealer();
        Raylib.EndDrawing();
    }
    
    private void DrawNewDealer()
    {
        string title = "New Dealer Approaching";
        int titleFontSize = 70;
        int centerX = Raylib.GetScreenWidth() / 2;
        UIDrawer.DrawTextWithOutline(title, centerX - Raylib.MeasureText(title, titleFontSize) / 2, 200, titleFontSize, 2, Color.Black, Color.SkyBlue);

        string dealerType = currentScene.DealerStrategy.Strategy.Name;
        int nameSize = 50;
        UIDrawer.DrawTextWithOutline(dealerType, centerX - Raylib.MeasureText(dealerType, nameSize) / 2, 350, nameSize, 2, Color.Black, Color.Yellow);

        string dealerDesc = currentScene.DealerStrategy.Strategy.Description;
        int descSize = 30;
        string[] dealerSplits = dealerDesc.Split('\n');
        for (int i = 0; i < dealerSplits.Length; i++)
        {
            UIDrawer.DrawTextWithOutline(dealerSplits[i], centerX - Raylib.MeasureText(dealerSplits[i], descSize) / 2, 450 + (i * 30), descSize, 2, Color.Black, Color.White);
        }
    }
}
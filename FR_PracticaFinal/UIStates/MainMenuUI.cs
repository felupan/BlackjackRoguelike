using System.Net.Mime;
using System.Numerics;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Managers;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.UIStates;

public class MainMenuUI : IUIState
{
    private int ringCount = 3;
    private float maxScale = 22f;
    private List<float> ringScales = new List<float>();
    private Texture2D ringTexture;
    private Texture2D background;
    private MainMenu mainMenuScene;
    
    public void Enter(IScene scene)
    {
        if (scene is not MainMenu mainMenu)
            throw new Exception("MainMenuUI requires a MainMenuScene");
        mainMenuScene = mainMenu;
        
        for (int i = 0; i < ringCount; i++)
        {
            ringScales.Add((i + 1) * maxScale);
        }

        ringTexture = Raylib.LoadTexture("Sprites/mainMenuRing.png");
        background = Raylib.LoadTexture("Sprites/mainMenuBg.jpg");
    }

    public void Exit(IScene scene)
    {
        Raylib.UnloadTexture(ringTexture);
    }
    
    public void Draw(IScene scene)
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        MovingBackground();
        DrawTitle();
        PlayButton();
        ExitButton();
        Raylib.EndDrawing();
    }

    private void MovingBackground()
    {
        float shrinkSpeed = 2f;
    
        for (int i = 0; i < ringCount; i++)
        {
            ringScales[i] -= shrinkSpeed * Raylib.GetFrameTime();
            if (ringScales[i] <= 0f)
                ringScales[i] = maxScale;
            
            Vector2 center = new Vector2(Raylib.GetScreenWidth() / 2f, Raylib.GetScreenHeight() / 2f);
            Vector2 origin = new Vector2(ringTexture.Width * ringScales[i] / 2f, ringTexture.Height * ringScales[i] / 2f);
            Rectangle source = new Rectangle(0, 0, ringTexture.Width, ringTexture.Height);
            Rectangle dest = new Rectangle(center.X, center.Y, ringTexture.Width * ringScales[i], ringTexture.Height * ringScales[i]);
            Raylib.DrawTexturePro(ringTexture, source, dest, origin, 0f, Color.White);
        }
    }

    private void PlayButton()
    {
        int width = 300;
        int height = 80;
        int centerX = Raylib.GetScreenWidth() / 2 - width / 2;
        Rectangle playRect = new Rectangle(centerX, 300, width, height);
        UIDrawer.DrawButton(playRect, "PLAY",60);

        Vector2 mousePos = Raylib.GetMousePosition();

        if (Raylib.CheckCollisionPointRec(mousePos, playRect) && Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            Game.Instance.SetScene(new SelectCharacterScene());
        }
    }

    private void ExitButton()
    {
        int width = 300;
        int height = 80;
        int centerX = Raylib.GetScreenWidth() / 2 - width / 2;
        Rectangle playRect = new Rectangle(centerX, 400, width, height);
        UIDrawer.DrawButton(playRect, "EXIT",60);

        Vector2 mousePos = Raylib.GetMousePosition();

        if (Raylib.CheckCollisionPointRec(mousePos, playRect) && Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            Environment.Exit(0);
        }
    }
    
    private void DrawTitle()
    {
        string title = "Blackjack Roguelike";
        int fontSize = 70;
        float amp = 15.0f; 
        float frequency = 1.0f; 
        float waveOffset = 0.3f;
        
        int realTotalWidth = 0;
        for (int i = 0; i < title.Length; i++)
        {
            realTotalWidth += Raylib.MeasureText(title[i].ToString(), fontSize);
        }
        
        int startX = Raylib.GetScreenWidth() / 2 - realTotalWidth / 2;
        int basePositionY = (Raylib.GetScreenHeight() / 2) - 250;

        int currentX = startX;

        for (int i = 0; i < title.Length; i++)
        {
            string character = title[i].ToString();
            int charWidth = Raylib.MeasureText(character, fontSize);

            float offset = (float)Math.Sin(Raylib.GetTime() * frequency + (i * waveOffset)) * amp;
            int charY = basePositionY + (int)offset;

            UIDrawer.DrawTextWithOutline(character, currentX, charY, fontSize, 2, Color.Black, Color.Red);
            
            currentX += charWidth;
        }
    }
}
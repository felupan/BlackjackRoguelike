using System.Numerics;
using System.Runtime.Intrinsics.X86;
using FR_PracticaFinal.Characters;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Managers;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.UIStates;

public class SelectCharacterUI : IUIState
{
    private const float baseScale = 2f;
    private SelectCharacterScene currentScene;
    private Dictionary<int, float> _characterScales = new Dictionary<int, float>();
    private Character[] characters = CharacterFactory.AvailableCharacters;
    
    public event Action<Character> OnCharacterSelected;
    
    public void Draw(IScene scene)
    {
        Raylib.DrawTexture(TextureManager.Instance.BackgroundImage, 0, 3, Color.White);
        DrawCharacterSelection();
    }

    public void Enter(IScene scene)
    {
        if (scene is not SelectCharacterScene selectCharacterScene)
            throw new Exception("This scene requires a SelectCharacterScene");

        currentScene = selectCharacterScene;
        
        for (int i = 0; i < characters.Length; i++)
            _characterScales[i] = baseScale;
    }

    public void Exit(IScene scene)
    {
        
    }

    private void DrawCharacterSelection()
    {
        UIDrawer.DrawSelectionOverlay();
        
        string title = "Select your Character";
        int titleFontSize = 40;
        int titleWidth = Raylib.MeasureText(title, titleFontSize);
        float centerX = Raylib.GetScreenWidth() / 2f - titleWidth / 2f;
        UIDrawer.DrawTextWithOutline(title, (int)centerX, 100, titleFontSize, 4, Color.Black, Color.White);
        
        DrawCharacters();
    }

    private void DrawCharacters()
    {
        const float spacing = 300f;
        const float spriteSize = 100f;
        float centerX = Raylib.GetScreenWidth() / 2f;
        float centerY = Raylib.GetScreenHeight() / 2f;
        Vector2 mousePos = Raylib.GetMousePosition();
        
        for (int i = 0; i < characters.Length; i++)
        {
            Character character = characters[i];
            float posX = centerX + (i - (characters.Length / 2f - 0.5f)) * spacing;
            float scaledSize = spriteSize * _characterScales[i];
        
            Rectangle cardRect = new Rectangle(
                posX - scaledSize / 2f,
                centerY - scaledSize / 2f,
                scaledSize,
                scaledSize
            );
            
            bool isHovered = Raylib.CheckCollisionPointRec(mousePos, cardRect);
            float targetScale = isHovered ? baseScale + 0.3f : baseScale;
            _characterScales[i] = Raymath.Lerp(_characterScales[i], targetScale, Raylib.GetFrameTime() * 10f);
            
            // dibujar sprite del personaje
            Rectangle source = new Rectangle(0, 0, character.Sprite.Width, character.Sprite.Height);
            Raylib.DrawTexturePro(character.Sprite, source, cardRect, new Vector2(0, 0), 0f, Color.White);
            
            // nombre del personaje
            int nameWidth = Raylib.MeasureText(character.Name, 33);
            UIDrawer.DrawTextWithOutline(character.Name, (int)posX - nameWidth / 2, (int)centerY + 60, 33, 2, Color.Black, Color.White);

            string health = $"HP: {character.InitialLives}";
            UIDrawer.DrawTextWithOutline(health, (int)posX - Raylib.MeasureText(health, 25) / 2, (int)centerY + 90, 25, 2, Color.Black, Color.SkyBlue);
            if (isHovered)
            {
                int descWidth = Raylib.MeasureText(character.UltimateDesc, 25);
                UIDrawer.DrawTextWithOutline(character.UltimateDesc, (int)posX - descWidth / 2, (int)centerY + 150, 25, 2, Color.Black, Color.White);
            }
            
            if (isHovered && Raylib.IsMouseButtonPressed(MouseButton.Left))
                OnCharacterSelected?.Invoke(character);
        }
    }
}
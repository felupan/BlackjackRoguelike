using Raylib_cs;

namespace FR_PracticaFinal.Managers;

public class TextureManager
{
    public static TextureManager Instance { get; private set; } = new TextureManager();
    public Texture2D Spritesheet { get; private set; }
    public Texture2D BackCard { get; private set; }
    public Texture2D EffectCardsSheet { get; private set; }
    public Texture2D SpecialHandHolder { get; private set; }
    public Texture2D BackgroundImage { get; private set; }
    public Texture2D CardSideDesc { get; private set; }
    public Texture2D FireEffectPin { get; private set; }
    public Texture2D MysteriousEffectPin { get; private set; }
    public Texture2D FireCharSprite { get; private set; }
    public Texture2D MysteriousCharSprite { get; private set; }

    public void Load()
    {
        Spritesheet = Raylib.LoadTexture("Sprites/cards_spritesheet.png");
        BackCard = Raylib.LoadTexture("Sprites/back_card_sprite.png");
        EffectCardsSheet = Raylib.LoadTexture("Sprites/effectCards.png");
        SpecialHandHolder = Raylib.LoadTexture("Sprites/cardHolder.png");
        BackgroundImage = Raylib.LoadTexture("Sprites/blackjackTableBackground.png");
        CardSideDesc = Raylib.LoadTexture("Sprites/cardDescSide.png");
        FireEffectPin = Raylib.LoadTexture("Sprites/fireEffectPin.png");
        MysteriousEffectPin = Raylib.LoadTexture("Sprites/mysteryEffectPin.png");
        FireCharSprite = Raylib.LoadTexture("Sprites/fireEffectPin.png");
        MysteriousCharSprite = Raylib.LoadTexture("Sprites/mysteryEffectPin.png");
    }
    
    public void Unload()
    {
        Raylib.UnloadTexture(Spritesheet);
        Raylib.UnloadTexture(BackCard);
        Raylib.UnloadTexture(EffectCardsSheet);
        Raylib.UnloadTexture(SpecialHandHolder);
        Raylib.UnloadTexture(CardSideDesc);
        Raylib.UnloadTexture(BackgroundImage);
        Raylib.UnloadTexture(FireEffectPin);
        Raylib.UnloadTexture(MysteriousEffectPin);
        Raylib.UnloadTexture(FireCharSprite);
        Raylib.UnloadTexture(MysteriousCharSprite);
    }
}
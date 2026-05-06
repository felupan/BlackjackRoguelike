using Raylib_cs;

public class TextureManager
{
    public static TextureManager Instance { get; private set; }
    public Texture2D Spritesheet { get; private set; }
    public Texture2D BackCard { get; private set; }
    public Texture2D EffectCardsSheet { get; private set; }
    public Texture2D SpecialHandHolder { get; private set; }
    public Texture2D BackgroundImage { get; private set; }
    public Texture2D CardSideDesc { get; private set; }
    
    public void Load()
    {
        Instance = this;
        Spritesheet = Raylib.LoadTexture("cards_spritesheet.png");
        BackCard = Raylib.LoadTexture("Sprites/back_card_sprite.png");
        EffectCardsSheet = Raylib.LoadTexture("Sprites/effectCards.png");
        SpecialHandHolder = Raylib.LoadTexture("Sprites/cardHolder.png");
        BackgroundImage = Raylib.LoadTexture("Sprites/blackjackTableBackground.png");
        CardSideDesc = Raylib.LoadTexture("Sprites/cardDescSide.png");
    }
    
    public void Unload()
    {
        Raylib.UnloadTexture(Spritesheet);
        Raylib.UnloadTexture(BackCard);
        Raylib.UnloadTexture(EffectCardsSheet);
        Raylib.UnloadTexture(SpecialHandHolder);
        Raylib.UnloadTexture(CardSideDesc);
        Raylib.UnloadTexture(BackgroundImage);
    }
}
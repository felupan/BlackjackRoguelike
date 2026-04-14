using System.Numerics;
using FR_PracticaFinal.Hands;
using Raylib_cs;
namespace FR_PracticaFinal;

public class UIManager
{
    private Texture2D _spritesheet;
    private Texture2D _backCard;
    public Sound CardSound { get; private set; }
    
    public static UIManager Instance { get; private set; }
    
    public UIManager()
    {
        if (Instance != null)
        {
            throw new Exception("UIManager already exists!");
        }
        Instance = this;
        _spritesheet = Raylib.LoadTexture("cards_spritesheet.png");
        _backCard = Raylib.LoadTexture("back_card_sprite.png");
        CardSound = Raylib.LoadSound("card_deal.ogg");
    }

    public void PlayCardSound(float volume = 0.4f)
    {
        if (!Raylib.IsSoundPlaying(CardSound))
        {
            Raylib.SetSoundVolume(CardSound,volume);
            Raylib.PlaySound(CardSound);
        }
    }
    
    public void DrawCard(NormalCard card, Vector2 pos, float scale = 1f)
    {
        Rectangle sourceRect = new Rectangle(((int)card.Rank - 1) * 56, (int)card.Suit * 80, 56, 80);
        Rectangle destRect = new Rectangle(pos.X, pos.Y, 56 * scale, 80 * scale);
        Raylib.DrawTexturePro(_spritesheet, sourceRect, destRect, Vector2.Zero, 0f, Color.White);
    }

    public void DrawCardBack(Vector2 pos, float scale = 1f)
    {
        Rectangle sourceRect = new Rectangle(0, 0, _backCard.Width, _backCard.Height);
        Rectangle destRect = new Rectangle(pos.X, pos.Y, 56 * scale, 80 * scale);
        Raylib.DrawTexturePro(_backCard, sourceRect, destRect, Vector2.Zero, 0f, Color.White);
    }

    public void ShowHand(Hand normalHand, Vector2 pos, int horizontalCardLimit, bool hideFirst, float scale = 1f, bool isCenter = false)
    {
        int cardsCounter = 0;
        float offsetX = 36f;
        float offsetY = 60f;
        int counterX = 0;
        int counterY = 0;
        int limitCounter = 0;
        float handCenterX = (Raylib.GetScreenWidth() / 2f) - ((56f - offsetX) * (horizontalCardLimit - 1) * scale) + 56f; ;
        if (isCenter) pos.X = handCenterX;
        foreach (var card in normalHand.Cards)
        {
            if (hideFirst && cardsCounter == 0)
                DrawCardBack(new Vector2(pos.X, pos.Y), scale);
            else
                DrawCard(card, new Vector2(pos.X + (offsetX * counterX), pos.Y + (offsetY * counterY)), scale);
            
            if (limitCounter < horizontalCardLimit - 1)
            {
                limitCounter++;
                counterX++;
            }
            else
            {
                limitCounter = 0;
                counterX = 0;
                counterY++;
            }

            cardsCounter++;
        }
    }

    public void DrawButton(Rectangle rect, string label)
    {
        int fontSize = 20;
        int textWidth = Raylib.MeasureText(label, fontSize);
        Vector2 mousePos = Raylib.GetMousePosition();
        bool isHovered = Raylib.CheckCollisionPointRec(mousePos, rect);
        
        Color color = isHovered ? Color.LightGray : Color.White;
        Raylib.DrawRectangleRec(rect, color);
        Raylib.DrawText(label, ((int)rect.Width / 2)  + (int)rect.X - (textWidth / 2) , ((int)rect.Height / 2) + (int)rect.Y - (fontSize / 2), fontSize, Color.Black);
    }

    public void DrawDeck(Vector2 pos, float cardsOffset, Deck deck, float scale = 1f)
    {
        for (int i = 0; i < deck.Count; i++)
        {
            Vector2 nextCardPos = new Vector2(pos.X + cardsOffset * i, pos.Y + cardsOffset * i);
            DrawCardBack(nextCardPos, scale);
        }
    }

    public void Unload()
    {
        Raylib.UnloadTexture(_spritesheet);
        Raylib.UnloadTexture(_backCard);
        Raylib.UnloadSound(CardSound);
    }
}
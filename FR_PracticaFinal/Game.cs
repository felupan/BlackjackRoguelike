using System.Numerics;
using Raylib_cs;
namespace FR_PracticaFinal;

public class Game
{
    private const int ScreenWidth = 1280 ;
    private const int ScreenHeight = 720;
    private Texture2D _spritesheet;
    private Hand playerHand = new Hand();
    private Deck _deck = new Deck(1);
    public void Run()
    {
        Raylib.InitWindow(ScreenWidth, ScreenHeight, "Blackjack Roguelike");
        Raylib.SetWindowState(ConfigFlags.UnfocusedWindow);
        Raylib.SetTargetFPS(60);
        
        Init();
        while (!Raylib.WindowShouldClose())
        {
            Update();
            Draw();
        }
        
        Unload();
        Raylib.CloseWindow();
    }

    private void Init()
    {
        //cosas iniciales
        _spritesheet = Raylib.LoadTexture("cards_spritesheet.png");
    }

    private void Update()
    {
        //actualizar datos
    }

    private void Draw()
    {
        Raylib.BeginDrawing();
        //dibujar lo que sea
        Raylib.ClearBackground(Color.DarkGreen);
        ShowHand(playerHand, new Vector2(300,300), 4);
        Raylib.DrawText($"Value: {playerHand.TotalValue}", 300, 200, 20, Color.Black);
        if (Button(new Rectangle(400, 100, 100, 100), "Hit"))
        {
            try
            {
                playerHand.AddCard(_deck.TakeCard());
            }
            catch (Exception e)
            {
                Console.WriteLine("New Shuffle");
                throw;
            }
        }
        
        Raylib.EndDrawing();
    }

    private void Unload()
    {
        //liberar texturas y más vainas
        Raylib.UnloadTexture(_spritesheet);
    }

    private void ShowCard(NormalCard card, Vector2 pos, float scale = 1f)
    {
        Rectangle sourceRect = new Rectangle(((int)card.Rank - 1) * 56, (int)card.Suit * 80, 56, 80);
        Rectangle destRect = new Rectangle(pos.X, pos.Y, 56 * scale, 80 * scale);
        Raylib.DrawTexturePro(_spritesheet, sourceRect, destRect, Vector2.Zero, 0f, Color.White);
    }

    private void ShowHand(Hand normalHand, Vector2 pos, int horizontalCardLimit)
    {
        float offsetX = 36f;
        float offsetY = 60f;
        int counterX = 0;
        int counterY = 0;
        int limitCounter = 0;
        foreach (var card in normalHand.Cards)
        {
            ShowCard(card, new Vector2(pos.X + (offsetX * counterX), pos.Y + (offsetY * counterY)), 2.1f);
            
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
        }
    }

    private bool Button(Rectangle rect, string label)
    {
        Vector2 mousePos = Raylib.GetMousePosition();
        bool isHovered = Raylib.CheckCollisionPointRec(mousePos, rect);
        bool isClicked = isHovered && Raylib.IsMouseButtonPressed(MouseButton.Left);

        Color color = isHovered ? Color.LightGray : Color.White;
        Raylib.DrawRectangleRec(rect, color);
        Raylib.DrawText(label, (int)rect.X + 10, (int)rect.Y + 10, 20, Color.Black);

        return isClicked;
    }
}
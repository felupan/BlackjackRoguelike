using System.Numerics;
using FR_PracticaFinal.Characters;
using FR_PracticaFinal.Persons;
using Raylib_cs;
namespace FR_PracticaFinal;

public class Game
{
    private const int ScreenWidth = 1280;
    private const int ScreenHeight = 720;
    private Vector2 screenCenter = new Vector2((float)ScreenHeight / 2, (float)ScreenHeight / 2);
    
    private Texture2D _spritesheet;
    
    private Rectangle hitRect;
    private Rectangle standRect;
    public int BustLimit { get; set; }
    public bool IsWaitingForDiscard { get; set; } = false;
    public  Player Player { get; private set; }
    public  Dealer Dealer { get; private set; }
    public Character SelectedCharacter { get; private set; }
    private readonly Deck deck = new Deck(1);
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
        BustLimit = 21;
        _spritesheet = Raylib.LoadTexture("cards_spritesheet.png");
        hitRect = new Rectangle(400, 100, 80, 30);
        standRect = new Rectangle(200, 100, 80, 30);
        SelectedCharacter = new FireCharacter();
        Player = new Player(SelectedCharacter);
        //subs eventos
        Player.OnPlayerStand += ClearPlayerHand;
        Console.WriteLine($"CenterX: {screenCenter.X}, CenterY: {screenCenter.Y}");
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
        ShowHand(Player.Hand, new Vector2(100,50), 4, 2.1f);
        Raylib.DrawText($"Value: {Player.Hand.TotalValue}", (int)screenCenter.X, (int)screenCenter.Y, 20, Color.Black);
        if (Button(hitRect, "Hit")) Player.Hit(deck);
        if (Button(standRect, "Stand")) Player.Stand();
        
        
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

    private void ShowHand(Hand normalHand, Vector2 pos, int horizontalCardLimit, float scale = 1f)
    {
        float offsetX = 36f;
        float offsetY = 60f;
        int counterX = 0;
        int counterY = 0;
        int limitCounter = 0;
        foreach (var card in normalHand.Cards)
        {
            ShowCard(card, new Vector2(pos.X + (offsetX * counterX), pos.Y + (offsetY * counterY)), scale);
            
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
        int fontSize = 20;
        int textWidth = Raylib.MeasureText(label, fontSize);
        Vector2 mousePos = Raylib.GetMousePosition();
        bool isHovered = Raylib.CheckCollisionPointRec(mousePos, rect);
        bool isClicked = isHovered && Raylib.IsMouseButtonPressed(MouseButton.Left);
        
        Color color = isHovered ? Color.LightGray : Color.White;
        Raylib.DrawRectangleRec(rect, color);
        Raylib.DrawText(label, ((int)rect.Width / 2)  + (int)rect.X - (textWidth / 2) , ((int)rect.Height / 2) + (int)rect.Y - (fontSize / 2), fontSize, Color.Black);

        return isClicked;
    }

    private void ClearPlayerHand()
    {
        Player.Hand.Cards.Clear();
    }
}
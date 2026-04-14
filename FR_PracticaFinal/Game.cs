using System.Numerics;
using FR_PracticaFinal.Characters;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Scenes;
using Raylib_cs;
namespace FR_PracticaFinal;

public class Game
{
    private IScene _currentScene;
    private void Update() => _currentScene.Update();
    private void Draw() => _currentScene.Draw();
    
    private const int ScreenWidth = 1280;
    private const int ScreenHeight = 720;
    private Vector2 screenCenter = new Vector2((float)ScreenWidth / 2, (float)ScreenHeight / 2);
    
    public int BustLimit { get; set; }
    public bool IsWaitingForDiscard { get; set; } = false;
    public  Player Player { get; private set; }
    public  Dealer Dealer { get; private set; }
    public Character SelectedCharacter { get; private set; }
    public readonly Deck Deck = new Deck(1);
    private UIManager _uiManager;
    public static Game Instance { get; private set; }
    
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
        if (Instance != null)
        {
            throw new Exception("Game already exists!");
        }
        Instance = this;
        Raylib.InitAudioDevice();
        _uiManager = new UIManager();
        SelectedCharacter = new FireCharacter();
        Player = new Player(SelectedCharacter);
        Dealer = new Dealer(Deck);
        _currentScene = new BoardScene(Player, Dealer);
        _currentScene.Init();
        //subs eventos
        Console.WriteLine($"CenterX: {screenCenter.X}, CenterY: {screenCenter.Y}");
    }

    private void Unload()
    {
        //liberar texturas y más vainas
        UIManager.Instance.Unload();
        Raylib.CloseAudioDevice();
    }

    public void SetScene(IScene newScene)
    {
        _currentScene = newScene;
    }
}
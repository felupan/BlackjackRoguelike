using System.Numerics;
using FR_PracticaFinal.Characters;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Managers;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Persons.DealersStrategy;
using FR_PracticaFinal.Scenes;
using Raylib_cs;
namespace FR_PracticaFinal;

public class Game
{
    public const int ScreenWidth = 1280;
    public const int ScreenHeight = 720;
    private Vector2 screenCenter = new Vector2((float)ScreenWidth / 2, (float)ScreenHeight / 2);
    
    public IScene CurrentScene { get; private set; }
    private void Update() => CurrentScene.Update();
    private void Draw() => CurrentScene.Draw();

    public int BaseBustLimit { get; } = 21;
    public int DealerBustModifier { get; set; }
    public int CardBustModifier { get; set; }
    public int BustLimit => BaseBustLimit + DealerBustModifier + CardBustModifier;
    
    public Player Player { get; set; }
    public Dealer Dealer { get; set; }
    public Deck Deck { get; set; }
    private AudioManager _audioManager;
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
        _audioManager = new AudioManager();
        TextureManager.Instance.Load();
        Console.WriteLine("TextureManager cargado");
        CurrentScene = new SelectCharacterScene();
        Console.WriteLine("SelectCharacterScene creada");
        CurrentScene.Enter();
        Console.WriteLine("Enter llamado");
        
    }

    private void Unload()
    {
        //liberar texturas y más vainas
        AudioManager.Instance.Unload();
        Raylib.CloseAudioDevice();
        TextureManager.Instance.Unload();
    }

    public void SetScene(IScene newScene)
    {
        CurrentScene.Exit();
        CurrentScene = newScene;
        CurrentScene.Enter();
    }
}
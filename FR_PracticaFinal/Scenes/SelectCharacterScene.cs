using FR_PracticaFinal.Characters;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Persons.DealersStrategy;
using FR_PracticaFinal.UIStates;
using Raylib_cs;

namespace FR_PracticaFinal.Scenes;

public class SelectCharacterScene : IScene
{
    public Character? SelectedCharacter { get; private set; }
    private SelectCharacterUI ui;
    
    public void Update()
    {
        
    }

    public void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.DarkGreen);
        ui.Draw(this);
        Raylib.EndDrawing();
    }

    public void Enter()
    {
        ui = new SelectCharacterUI();
        Console.WriteLine("He entrado a SelectCharacter");
        ui.Enter(this);
        ui.OnCharacterSelected += OnCharacterSelected;
    }

    public void Exit()
    {
        ui.OnCharacterSelected -= OnCharacterSelected;
        ui.Exit(this);
    }
    
    private void OnCharacterSelected(Character character)
    {
        SelectedCharacter = character;
        Game.Instance.SetScene(new BoardScene(new Player(character), new Dealer(new NormalDealerStrategy())));
    }
}
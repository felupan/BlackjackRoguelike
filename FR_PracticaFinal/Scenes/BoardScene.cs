using System.Numerics;
using FR_PracticaFinal.BattleStates;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.UIStates;
using Raylib_cs;

namespace FR_PracticaFinal.Scenes;

public class BoardScene : IScene
{
    public IBattleState CurrentState { get; private set; }
    public BoardUI CurrentDrawState { get; private set; }
    public Player Player { get; private set; }
    public Dealer Dealer { get; private set; }
    public Deck Deck { get; private set; }
    public event Action<IBattleState, BoardScene> OnStateChange;

    public BoardScene(Player player, Dealer dealer)
    {
        Player = player;
        Dealer = dealer;
        Deck = new Deck(2);
    }

    public void Enter()
    {
        CurrentState = new Draft();
        CurrentDrawState = new BoardUI();
        CurrentState.Enter(this);
        CurrentDrawState.Enter(this);
        Game.Instance.Player = Player;
        Game.Instance.Dealer = Dealer;
        Game.Instance.Deck = Deck;
    }

    public void Exit()
    {
        CurrentState.Exit(this);
        CurrentDrawState.Exit(this);
    }

    public void SetState(IBattleState newState)
    {
        CurrentState?.Exit(this);
        CurrentState = newState;
        CurrentState.Enter(this);
        OnStateChange?.Invoke(newState, this);
    }
    
    public void Update()
    {
        CurrentState.Update(this);
    }
    
    public void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.DarkGreen);
        CurrentDrawState.Draw(this);
        Raylib.EndDrawing();
    }
}
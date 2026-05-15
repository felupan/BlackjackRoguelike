using FR_PracticaFinal.Characters;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Managers;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.UIStates;
using Raylib_cs;

namespace FR_PracticaFinal.Scenes;

public class NewDealer(Dealer dealerStrategy, Character character) : IScene
{
    public Dealer DealerStrategy { get; private set; }
    private NewDealerUI drawState;
    private float timer;

    public void Enter()
    {
        DealerStrategy = dealerStrategy;
        drawState = new NewDealerUI();
        drawState.Enter(this);
    }

    public void Exit()
    {
        drawState.Exit(this);
    }
    public void Update()
    {
        timer += Raylib.GetFrameTime();
        
        if (timer >= 5f)
        {
            timer = 0f;
            Game.Instance.SetScene(new BoardScene(new Player(character), new Dealer(DealerStrategy.Strategy)));
        }
    }

    public void Draw()
    {
        drawState.Draw(this);
    }
}
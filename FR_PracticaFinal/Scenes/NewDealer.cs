using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Managers;
using FR_PracticaFinal.UIStates;
using Raylib_cs;

namespace FR_PracticaFinal.Scenes;

public class NewDealer : IScene
{
    private NewDealerUI drawState;
    public void Enter()
    {
        drawState = new NewDealerUI();
        drawState.Enter(this);
    }

    public void Exit()
    {
        drawState.Exit(this);
    }
    public void Update()
    {
        
    }

    public void Draw()
    {
        drawState.Draw(this);
    }
}
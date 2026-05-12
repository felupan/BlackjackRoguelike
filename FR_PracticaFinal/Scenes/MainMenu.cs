using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.UIStates;

namespace FR_PracticaFinal.Scenes;

public class MainMenu : IScene
{
    private MainMenuUI drawState;
    public void Enter()
    {
        drawState = new MainMenuUI();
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
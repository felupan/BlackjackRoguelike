using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.UIStates;

public class MainMenuUI : IUIState
{
    private MainMenu mainMenuScene;
    
    public void Draw(IScene scene)
    {
        
    }

    public void Enter(IScene scene)
    {
        if (scene is MainMenu mainMenu)
        {
            mainMenuScene = mainMenu;
        }
    }

    public void Exit(IScene scene)
    {
        
    }
}
namespace FR_PracticaFinal.Interfaces;

public interface IUIState
{
    public void Draw(IScene scene);
    public void Enter(IScene scene);
    public void Exit(IScene scene);
}   
using FR_PracticaFinal.Scenes;
using FR_PracticaFinal.UIStates;

namespace FR_PracticaFinal.Interfaces;

public interface IBoardUISubState
{
    public void Enter(BoardScene scene);
    public void Exit(BoardScene scene);
    public void Draw(BoardScene scene);
    public void Unload();
}
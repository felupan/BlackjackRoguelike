using FR_PracticaFinal.Scenes;
namespace FR_PracticaFinal.Interfaces;

public interface IBattleState
{
    public void Update(BoardScene ctx);
    public void Enter(BoardScene ctx);
    public void Exit(BoardScene ctx);
}
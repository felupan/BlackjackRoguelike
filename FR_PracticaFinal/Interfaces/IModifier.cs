using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.Interfaces;

public interface IModifier
{
    void Update(BoardScene ctx);
    void ApplyModifier(BoardScene ctx);
    void OnTurnEnd();
    bool IsExpired { get; }
}
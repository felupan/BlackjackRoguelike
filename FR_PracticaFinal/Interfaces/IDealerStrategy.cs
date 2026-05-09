using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.Interfaces;

public interface IDealerStrategy
{
    public string Name { get; }
    public string Description { get; }
    bool ShouldDrawCard(Dealer dealer);
    void OnRoundWon(BoardScene ctx);
    void OnRoundLost(BoardScene ctx);
}
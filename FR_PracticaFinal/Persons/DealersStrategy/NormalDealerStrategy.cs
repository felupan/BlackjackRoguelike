using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.Persons.DealersStrategy;

public class NormalDealerStrategy : IDealerStrategy
{
    public string Name { get; private set; } = "Normal Dealer";
    public string Description { get; private set; } = "He's just a cutie patootie dealer.\nNot big deal";
    public bool ShouldDrawCard(Dealer dealer) => dealer.Hand.TotalValue < 17;
    public void OnRoundWon(BoardScene ctx) { }
    public void OnRoundLost(BoardScene ctx) { }
}
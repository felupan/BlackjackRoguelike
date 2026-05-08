using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.Persons.DealersStrategy;

public class NormalDealerStrategy : IDealerStrategy
{
    public bool ShouldDrawCard(Dealer dealer) => dealer.Hand.TotalValue < 17;
    public void OnRoundWon(BoardScene ctx) { }
    public void OnRoundLost(BoardScene ctx) { }
}
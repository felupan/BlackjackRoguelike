using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.Persons.DealersStrategy;

public class DefensiveDealerStrategy : IDealerStrategy
{
    public bool ShouldDrawCard(Dealer dealer) => dealer.Hand.TotalValue < 15;

    public void OnRoundWon(BoardScene ctx)
    {
        
    }

    public void OnRoundLost(BoardScene ctx)
    {
        
    }
}
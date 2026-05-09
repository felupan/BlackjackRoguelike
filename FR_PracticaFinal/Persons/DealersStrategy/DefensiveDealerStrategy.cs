using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.Persons.DealersStrategy;

public class DefensiveDealerStrategy : IDealerStrategy
{
    public string Name { get; private set; } = "Defensive Dealer";
    public string Description { get; private set; } = "Every two rounds he loses heals 1 HP";
    private int loseCounter;
    public bool ShouldDrawCard(Dealer dealer) => dealer.Hand.TotalValue < 15;

    public void OnRoundWon(BoardScene ctx)
    {
        
    }

    public void OnRoundLost(BoardScene ctx)
    {
        loseCounter++;
        bool canHeal = loseCounter % 2 == 0;
        if (canHeal)
        {
            ctx.Dealer.AddLives();
        }
    }
}
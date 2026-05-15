using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.Persons.DealersStrategy;

public class AggressiveDealerStrategy : IDealerStrategy
{
    public string Name { get; private set; } = "Aggressive Dealer";
    public string Description { get; private set; } = "Everytime he wins, decrease the bust limit\nby one. Resets if he lose";
    private int bustLimitReduction;
    public bool ShouldDrawCard(Dealer dealer) => dealer.Hand.TotalValue < (19 - bustLimitReduction);

    public void OnRoundWon(BoardScene ctx)
    {
        bustLimitReduction++;
        Game.Instance.DealerBustModifier -= 1;
    }

    public void OnRoundLost(BoardScene ctx)
    {
        Game.Instance.DealerBustModifier += bustLimitReduction;
        bustLimitReduction = 0;
    }
}
using FR_PracticaFinal.BattleStates;
using FR_PracticaFinal.Characters;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.Persons;

public class Dealer : Person
{
    public bool RevealHiddenCard { get; set; } = false;
    public int StandLimit { get; protected set; }
    public IDealerStrategy Strategy { get; private set; }
    public event Action OnDealerStand;
    public event Action OnDealerBust;

    public Dealer(IDealerStrategy strategy) : base()
    {
        Strategy = strategy;
    }
    
    public override void Turn()
    {
        HasStand = false;
        if (Strategy.ShouldDrawCard(this))
        {
            Hand.AddCard(Game.Instance.Deck.TakeCard());
        }
        else if (Hand.TotalValue > Game.Instance.BustLimit) 
            OnDealerBust?.Invoke();
        else
        {
            HasStand = true;
            OnDealerStand?.Invoke();
        }
    }
}
using FR_PracticaFinal.BattleStates;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.Persons;

public class Dealer : Person
{
    public bool RevealHiddenCard { get; set; } = false;
    
    public int StandLimit { get; protected set; }
    private int _bustLimit;

    public int BustLimit
    {
        get => _bustLimit;
        set
        {
            if (value is >= 0 and <= 30) _bustLimit = value;
            else _bustLimit = 21;
        }
    }

    public event Action OnDealerStand;
    public event Action OnDealerBust;

    public Dealer() : base()
    {
        StandLimit = 17;
        BustLimit = 21;
    }
    
    public override void Turn()
    {
        HasStand = false;
        if (Hand.TotalValue < StandLimit)
        {
            Hand.AddCard(Game.Instance.Deck.TakeCard());
            AudioManager.Instance.PlayCardSound();
        }
        else if (Hand.TotalValue > BustLimit) 
            OnDealerBust?.Invoke();
        else
        {
            HasStand = true;
            OnDealerStand?.Invoke();
        }
    }
}
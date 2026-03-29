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
            if (value >= 0 && value <= 30) _bustLimit = value;
            else _bustLimit = 21;
        }
    }

    public event Action OnDealerStand;
    public event Action OnDealerBust;
    private Deck _deck;

    public Dealer(Deck deck) : base()
    {
        _deck = deck;
        StandLimit = 17;
        BustLimit = 21;
    }
    
    public override void Turn()
    {
        while (Hand.TotalValue < StandLimit)
        {
            Hand.AddCard(_deck.TakeCard());
        }
    
        if (Hand.TotalValue > BustLimit) 
            OnDealerBust?.Invoke();
        else 
            OnDealerStand?.Invoke();
    }

    private void AddDealerCard(Deck deck)
    {
        Hand.AddCard(deck.TakeCard());
    }
}
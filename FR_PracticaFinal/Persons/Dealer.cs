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
            if (value >= 0 && value <= 30) _bustLimit = value;
            else _bustLimit = 21;
        }
    }

    public event Action<BoardScene.BoardState> OnDealerStand;
    public event Action<BoardScene.BoardState> OnDealerBust;
    private Deck _deck;

    public Dealer(Deck deck) : base()
    {
        _deck = deck;
        StandLimit = 17;
        BustLimit = 21;
    }
    
    public override void Turn()
    {
        HasStand = false;
        if (Hand.TotalValue < StandLimit)
        {
            Hand.AddCard(_deck.TakeCard());
            UIManager.Instance.PlayCardSound();
        }
        else if (Hand.TotalValue > BustLimit) 
            OnDealerBust?.Invoke(BoardScene.BoardState.Resolution);
        else
        {
            HasStand = true;
            OnDealerStand?.Invoke(BoardScene.BoardState.Resolution);
        }
    }
}
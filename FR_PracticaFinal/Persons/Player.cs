using FR_PracticaFinal.Characters;
using FR_PracticaFinal.Hands;

namespace FR_PracticaFinal.Persons;

public class Player : Person, IPlayable
{
    public SpecialHand SpecialHand { get; private set; } = new();
    public bool HasShield { get; set; } = false;
    public Character Character { get; private set; }
    public event Action? OnPlayerStand;
    public event Action OnPlayerBust;
    public event Action OnPlayerBlackjack;

    public Player(Character character) : base()
    {
        Character = character;
        Lives = character.InitialLives;
    }
    
    public override void Turn()
    {
        HasStand = false;
    }

    public void Hit(Deck deck)
    {
        Hand.AddCard(deck.TakeCard());
        CheckHandValue();
    }

    public void Stand()
    {
        HasStand = true;
        OnPlayerStand?.Invoke();
    }

    public void BlackjackConditions()
    {
        bool isLimit = Hand.TotalValue == Game.Instance.BustLimit;
        bool hasTwoCards = Hand.Cards.Count == 2;
        if (!isLimit || !hasTwoCards) return;
        foreach (NormalCard card in Hand.Cards)
        {
            if (card.Rank is Card.Ranks.Jack || card.Rank is Card.Ranks.Queen || card.Rank is Card.Ranks.King)
                OnPlayerBlackjack?.Invoke();
        }
    }

    public void DebugUltimate()
    {
        OnPlayerBlackjack?.Invoke();
    }
    
    public void CheckHandValue()
    {
        if (Hand.TotalValue > Game.Instance.BustLimit)
            OnPlayerBust?.Invoke();
        else if (Hand.TotalValue == 21 && Hand.Cards.Count > 2)
            OnPlayerStand?.Invoke();
    }
}
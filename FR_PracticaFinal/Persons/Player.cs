using FR_PracticaFinal.Characters;
using FR_PracticaFinal.Hands;

namespace FR_PracticaFinal.Persons;

public class Player : Person, IPlayable
{
    public SpecialHand SpecialHand { get; private set; } = new();
    public bool HasStand { get; private set; }
    public bool HasShield { get; set; } = false;
    public Character Character { get; private set; }
    public event Action? OnPlayerStand;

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
    }

    public void Stand()
    {
        HasStand = true;
        OnPlayerStand?.Invoke();
    }
}
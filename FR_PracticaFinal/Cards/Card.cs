namespace FR_PracticaFinal;

public abstract class Card
{
    public enum Suits
    {
        Heart,
        Spade,
        Diamond,
        Club
    }

    public enum Ranks
    {
        As = 1,
        Two,
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine,
        Ten,
        Jack,
        Queen,
        King
    }
    
    public Ranks Rank { get; private set; }
    public Suits Suit { get; private set; }

    public int NumericalValue => Rank switch
    {
        Ranks.As => 1,
        Ranks.Jack or Ranks.Queen or Ranks.King => 10,
        _ => (int)Rank
    };

    public string DisplayName => Rank switch
    {
        Ranks.As => "A",
        Ranks.Jack => "J",
        Ranks.Queen => "Q",
        Ranks.King => "K",
        _ => ((int)Rank).ToString()
    };

    public Card(Ranks rank, Suits suit)
    {
        Rank = rank;
        Suit = suit;
    }
}
using System.Collections;

namespace FR_PracticaFinal;

public class Deck
{
    private Stack<NormalCard> GameDeck = new Stack<NormalCard>();
    private List<NormalCard> discardPile = new List<NormalCard>();

    private int _numberOfDecks;
    private int NumberOfDecks
    {
        get => _numberOfDecks;
        init
        {
            if (value >= 1) _numberOfDecks = value;
        }
    }
    public int Count => GameDeck.Count;
    private Random rng = new Random();
    public event Action OnDeckEmpty;

    public Deck(int numberOfDecks)
    {
        NumberOfDecks = numberOfDecks;
        GenerateDeck(NumberOfDecks);
    }

    private void GenerateDeck(int numberOfDecks)
    {
        for (int i = 0; i < numberOfDecks; i++)
        {
            List<NormalCard> temporalDeck = new List<NormalCard>();
            foreach (Card.Suits suit in Enum.GetValues(typeof(Card.Suits)))
            {
                foreach (Card.Ranks rank in Enum.GetValues(typeof(Card.Ranks)))
                {
                    temporalDeck.Add(new NormalCard(rank, suit));
                }
            }

            // Fisher-Yates shuffle
            ShuffleList(temporalDeck);

            foreach (var card in temporalDeck)
            {
                GameDeck.Push(card);
            }
        }
    }

    private void ShuffleList(List<NormalCard> temporalDeck)
    {
        int n = temporalDeck.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            NormalCard value = temporalDeck[k];
            temporalDeck[k] = temporalDeck[n];
            temporalDeck[n] = value;
        }
    }

    private void Reshuffle()
    {
        ShuffleList(discardPile);
        foreach (NormalCard card in discardPile)
        {
            GameDeck.Push(card);
        }
        discardPile.Clear();
    }

    public NormalCard TakeCard()
    {
        if (GameDeck.Count == 0)
        {
            if (discardPile.Count == 0)
                throw new Exception("No cards available.");
            
            Reshuffle();
        }

        NormalCard returnCard = GameDeck.Pop();
        discardPile.Add(returnCard);
        return returnCard;
    }
}
using System.Collections;

namespace FR_PracticaFinal;

public class Deck
{
    public Stack<NormalCard> GameDeck = new Stack<NormalCard>();

    private int _numberOfDecks;
    public int NumberOfDecks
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

    public NormalCard TakeCard()
    {
        try
        {
            return GameDeck.Pop();
        }
        catch (Exception e)
        {
            // empty. generate new deck (shuffle)
            OnDeckEmpty?.Invoke();
            GenerateDeck(NumberOfDecks);
            return GameDeck.Pop();
        }
    }
}
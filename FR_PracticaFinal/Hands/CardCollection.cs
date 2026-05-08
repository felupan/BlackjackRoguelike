namespace FR_PracticaFinal;

public class CardCollection<T>
{
    public List<T> Cards { get; private set; } = new();

    protected int Count => Cards.Count;
    
    public CardCollection() {}

    public CardCollection(List<T> initialCards)
    {
        Cards = initialCards;
    }

    public virtual void AddCard(T card)
    {
        Cards.Add(card);
        AudioManager.Instance.PlayCardSound();
    }

    public void RemoveCard(T card)
    {
        if (!Cards.Remove(card)) Console.WriteLine("Cannot remove: Card not found");
        else Cards.Remove(card);
    }
}
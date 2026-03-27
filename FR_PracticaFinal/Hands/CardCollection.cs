namespace FR_PracticaFinal;

public class CardCollection<T>
{
    public List<T> Cards = new List<T>();

    protected int Count => Cards.Count;
    
    public CardCollection() {}

    public CardCollection(List<T> initialCards)
    {
        Cards = initialCards;
    }

    public virtual void AddCard(T card)
    {
        Cards.Add(card);
    }

    public void RemoveCard(T card)
    {
        if (!Cards.Remove(card)) Console.WriteLine("Cannot remove: Card not found");
    }
}
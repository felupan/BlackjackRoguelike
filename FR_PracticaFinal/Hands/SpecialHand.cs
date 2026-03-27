namespace FR_PracticaFinal.Hands;

public class SpecialHand : CardCollection<EffectCard>, IInteractable
{
    public event Action<EffectCard> OnCardUsed;
    
    public SpecialHand() : base() {}

    public void UseCard(EffectCard card)
    {
        //Invoke event
        OnCardUsed?.Invoke(card);
        RemoveCard(card);
    }

    public override void AddCard(EffectCard card)
    {
        if (Count >= 4)
        {
            Console.WriteLine("Cannot Add: Hand is full");
            return;
        }
        base.AddCard(card);
    }
}
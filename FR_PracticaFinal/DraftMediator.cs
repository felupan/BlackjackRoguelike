using FR_PracticaFinal.Enums;

namespace FR_PracticaFinal;

public class DraftMediator
{
    public static event Action<List<EffectCardsType>>? OnDraftAvailable;
    public static event Action<EffectCard>? OnCardSelected;

    public static void NotifyDraftAvailable(List<EffectCardsType> cards) 
        => OnDraftAvailable?.Invoke(cards);

    public static void NotifyCardSelected(EffectCard card) 
        => OnCardSelected?.Invoke(card);
    
    public static void Reset()
    {
        OnDraftAvailable = null;
        OnCardSelected = null;
    }
}
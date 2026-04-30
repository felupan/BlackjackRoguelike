using FR_PracticaFinal.Enums;

namespace FR_PracticaFinal.Cards.EffectCards;

public class DiscardCard : EffectCard
{
    private static string desc = "Discard a card from\nyour normal hand";
    public DiscardCard() : base("Discard", desc, EffectCardsType.Discard) {}
    
    public override void ApplyEffect(Game game)
    {
        game.IsWaitingForDiscard = true;
    }
}
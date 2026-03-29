namespace FR_PracticaFinal.Cards.EffectCards;

public class DiscardCard : EffectCard
{
    private static string desc = "Discard a card from your normal hand";
    public DiscardCard() : base("Discard", desc) {}
    
    public override void ApplyEffect(Game game)
    {
        game.IsWaitingForDiscard = true;
    }
}
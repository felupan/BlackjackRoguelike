namespace FR_PracticaFinal.Cards.EffectCards;

public class PeekCard : EffectCard
{
    private static string desc = "Take a look to the dealer's hidden card this round";
    public PeekCard() : base("Peek", desc) {}

    public override void ApplyEffect(Game game)
    {
        //show first dealer card (hidden)
        game.Dealer.RevealHiddenCard = true;
    }
}
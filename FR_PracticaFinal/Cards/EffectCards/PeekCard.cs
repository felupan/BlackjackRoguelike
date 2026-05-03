using FR_PracticaFinal.Enums;

namespace FR_PracticaFinal.Cards.EffectCards;

public class PeekCard : EffectCard
{
    private static string desc = "Take a look to\nthe dealer's hidden card\nthis round";
    public PeekCard() : base("Peek", desc, EffectCardsType.Peek) {}

    public override void ApplyEffect()
    {
        //show first dealer card (hidden)
        Game.Instance.Dealer.RevealHiddenCard = true;
    }
}
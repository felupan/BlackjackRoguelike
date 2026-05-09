using FR_PracticaFinal.Enums;
using FR_PracticaFinal.Interfaces;

namespace FR_PracticaFinal.Cards.EffectCards;

public class LimitCard : EffectCard
{
    private static string desc = "Add 4 points to\nthe limit this round";
    public LimitCard() : base("Beyond Limits", desc, EffectCardsType.Limit) {}
    
    public override void ApplyEffect()
    {
        Game.Instance.CardBustModifier += 4;
    }
}
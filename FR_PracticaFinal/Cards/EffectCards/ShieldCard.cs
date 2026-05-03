using FR_PracticaFinal.Enums;

namespace FR_PracticaFinal.Cards.EffectCards;

public class ShieldCard : EffectCard
{
    private static string desc = "Gain a shield that\nprotects you from a bust\nthis round";
    public ShieldCard() : base("Shield", desc, EffectCardsType.Shield) {}
    
    public override void ApplyEffect()
    {
        Game.Instance.Player.HasShield = true;
    }
}
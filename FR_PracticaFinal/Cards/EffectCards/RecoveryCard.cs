using FR_PracticaFinal.Enums;

namespace FR_PracticaFinal.Cards.EffectCards;

public class RecoveryCard : EffectCard
{
    private static string desc = "Recover 1 health point";
    public RecoveryCard() : base("Recovery", desc, EffectCardsType.Recovery) {}
    
    public override void ApplyEffect()
    {
        if (Game.Instance.Player.Lives == Game.Instance.Player.MaxLives) return;
        Game.Instance.Player.Lives += 1;
    }
}
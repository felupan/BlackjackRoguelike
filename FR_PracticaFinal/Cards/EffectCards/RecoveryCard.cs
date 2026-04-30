using FR_PracticaFinal.Enums;

namespace FR_PracticaFinal.Cards.EffectCards;

public class RecoveryCard : EffectCard
{
    private static string desc = "Recover 1 health point";
    public RecoveryCard() : base("Recovery", desc, EffectCardsType.Recovery) {}
    
    public override void ApplyEffect(Game game)
    {
        if (game.Player.Lives == game.Player.MaxLives) return;
        game.Player.Lives += 1;
    }
}
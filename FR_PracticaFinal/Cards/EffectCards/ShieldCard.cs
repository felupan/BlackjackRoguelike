namespace FR_PracticaFinal.Cards.EffectCards;

public class ShieldCard : EffectCard
{
    private static string desc = "Gain a shield that protects you from a bust this round";
    public ShieldCard() : base("Shield", desc) {}
    
    public override void ApplyEffect(Game game)
    {
        game.Player.HasShield = true;
    }
}
using FR_PracticaFinal.Interfaces;

namespace FR_PracticaFinal.Cards.EffectCards;

public class LimitCard : EffectCard
{
    private static string desc = "Add 4 points to the limit this round";
    public LimitCard() : base("Beyond Limits", desc) {}
    
    public override void ApplyEffect(Game game)
    {
        game.BustLimit += 4;
    }
}
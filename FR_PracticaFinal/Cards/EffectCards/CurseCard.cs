namespace FR_PracticaFinal.Cards.EffectCards;

public class CurseCard : EffectCard
{
    private static string desc = "Add 3 points to the dealer's hand";
    public CurseCard() : base("Curse", desc) {}
    
    public override void ApplyEffect(Game game)
    {
        game.Dealer.Hand.AddCard(new CurseNormalCard(Card.Ranks.Three));
    }
}
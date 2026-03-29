namespace FR_PracticaFinal.Cards.EffectCards;

public class MirrorCard : EffectCard
{
    private static string desc = "Add a copy of your last card to your hand";
    public MirrorCard() : base("Mirror", desc) {}
    public override void ApplyEffect(Game game)
    {
        NormalCard cardToAdd = game.Player.Hand.Cards[^1];
        game.Player.Hand.AddCard(new NormalCard(cardToAdd.Rank, cardToAdd.Suit));
    }
}
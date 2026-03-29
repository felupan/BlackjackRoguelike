namespace FR_PracticaFinal.Cards.EffectCards;

public class PastJourneyCard : EffectCard
{
    private static string desc = "Add a copy of your first card to your hand";
    public PastJourneyCard() : base("Past Journey", desc) {}

    public override void ApplyEffect(Game game)
    {
        NormalCard cardToAdd = game.Player.Hand.Cards[0];
        game.Player.Hand.AddCard(new NormalCard(cardToAdd.Rank, cardToAdd.Suit));
    }
}
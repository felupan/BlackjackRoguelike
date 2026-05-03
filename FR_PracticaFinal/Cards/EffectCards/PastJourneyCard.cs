using FR_PracticaFinal.Enums;

namespace FR_PracticaFinal.Cards.EffectCards;

public class PastJourneyCard : EffectCard
{
    private static string desc = "Add a copy of your\nfirst card to your hand";
    public PastJourneyCard() : base("Past Journey", desc, EffectCardsType.PastJourney) {}

    public override void ApplyEffect()
    {
        NormalCard cardToAdd = Game.Instance.Player.Hand.Cards[0];
        Game.Instance.Player.Hand.AddCard(new NormalCard(cardToAdd.Rank, cardToAdd.Suit));
    }
}
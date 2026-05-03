using FR_PracticaFinal.Enums;

namespace FR_PracticaFinal.Cards.EffectCards;

public class CurseCard : EffectCard
{
    private static string desc = "Add 3 points to\nthe dealer's hand";
    public CurseCard() : base("Curse", desc, EffectCardsType.Curse) {}
    
    public override void ApplyEffect()
    {
        Game.Instance.Dealer.Hand.AddCard(new CurseNormalCard(Card.Ranks.Three));
    }
}
using FR_PracticaFinal.Enums;

namespace FR_PracticaFinal.Cards.EffectCards;

public class BlackMagicCard : EffectCard
{
    private static string desc = "Add a copy of\nthe dealer's last card\nto your hand";
    public BlackMagicCard() : base("Black Magic", desc, EffectCardsType.BlackMagic) {}
    
    public override void ApplyEffect()
    {
        NormalCard cardToAdd = Game.Instance.Dealer.Hand.Cards[^1];
        Game.Instance.Player.Hand.AddCard(new NormalCard(cardToAdd.Rank, cardToAdd.Suit));
    }
}
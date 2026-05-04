using FR_PracticaFinal.Enums;
using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.Cards.EffectCards;

public class BlackMagicCard : EffectCard
{
    private static string desc = "Add a copy of\nthe dealer's last card\nto your hand";
    public BlackMagicCard() : base("Black Magic", desc, EffectCardsType.BlackMagic) {}
    
    public override void ApplyEffect()
    {
        if (Game.Instance.CurrentScene is not BoardScene boardScene) return;
        NormalCard lastCard = boardScene.Dealer.Hand.Cards[^1];
        boardScene.Player.Hand.AddCard(lastCard);
    }
}
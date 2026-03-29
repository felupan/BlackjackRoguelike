namespace FR_PracticaFinal.Cards.EffectCards;

public class BlackMagicCard : EffectCard
{
    private static string desc = "Add a copy of the dealer's last card tou your hand";
    public BlackMagicCard() : base("Black Magic", desc) {}
    
    public override void ApplyEffect(Game game)
    {
        NormalCard cardToAdd = game.Dealer.Hand.Cards[^1];
        game.Player.Hand.AddCard(new NormalCard(cardToAdd.Rank, cardToAdd.Suit));
    }
}
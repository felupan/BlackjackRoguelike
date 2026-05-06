using FR_PracticaFinal.Cards.EffectCards;
using FR_PracticaFinal.Enums;
using Raylib_cs;

namespace FR_PracticaFinal.Characters;

public class FireCharacter : Character
{
    private Random rng = new Random();
    private Sound fireUltimate;
    public FireCharacter() : base()
    {
        InitialLives = 4;
        fireUltimate = Raylib.LoadSound("SFX/fireUltimateSound.ogg");
    }

    public override void Ultimate()
    {
        // draw 2 special cards
        EffectCardsType[] allTypes = Enum.GetValues<EffectCardsType>();
        for (int i = 0; i < 2; i++)
        {
            EffectCardsType randomCardType = allTypes[rng.Next(allTypes.Length)];
            Game.Instance.Player.SpecialHand.AddCard(EffectCardsFactory.Create(randomCardType));
        }
        PlayUltimateSound();
    }

    public override void PlayUltimateSound()
    {
        AudioManager.Instance.PlaySound(fireUltimate, 0.7f);
    }
}
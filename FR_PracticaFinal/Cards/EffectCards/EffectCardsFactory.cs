using FR_PracticaFinal.Enums;

namespace FR_PracticaFinal.Cards.EffectCards;

public static class EffectCardsFactory
{
    public static EffectCard Create(EffectCardsType type)
    {
        return type switch
        {
            EffectCardsType.BlackMagic => new BlackMagicCard(),
            EffectCardsType.Curse => new CurseCard(),
            EffectCardsType.Discard => new DiscardCard(),
            EffectCardsType.Limit => new LimitCard(),
            EffectCardsType.Mirror => new MirrorCard(),
            EffectCardsType.PastJourney => new PastJourneyCard(),
            EffectCardsType.Peek => new PeekCard(),
            EffectCardsType.Recovery => new RecoveryCard(),
            EffectCardsType.Shield => new ShieldCard(),
            _ => throw new ArgumentOutOfRangeException(nameof(type), "Tipo de carta no reconocido")
        };
    }
}
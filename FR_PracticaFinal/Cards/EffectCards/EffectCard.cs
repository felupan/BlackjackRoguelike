using FR_PracticaFinal.Enums;
using FR_PracticaFinal.Interfaces;

namespace FR_PracticaFinal;

public abstract class EffectCard
{
    public string CardName { get; init; }
    public string Description { get; init; }
    public EffectCardsType Type { get; init; }

    public EffectCard(string cardName, string description, EffectCardsType type)
    {
        CardName = cardName;
        Description = description;
        Type = type;
    }

    public abstract void ApplyEffect(Game scene);
}
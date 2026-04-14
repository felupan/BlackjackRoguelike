using FR_PracticaFinal.Interfaces;

namespace FR_PracticaFinal;

public abstract class EffectCard
{
    public string CardName { get; init; }
    public string Description { get; init; }

    public EffectCard(string cardName, string description)
    {
        CardName = cardName;
        Description = description;
    }

    public abstract void ApplyEffect(Game scene);
}
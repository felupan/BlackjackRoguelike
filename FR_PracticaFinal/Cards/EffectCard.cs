namespace FR_PracticaFinal;

public abstract class EffectCard
{
    public string CardName { get; init; }

    public EffectCard(string cardName)
    {
        CardName = cardName;
    }

    public abstract void ApplyEffect(Game game);
}
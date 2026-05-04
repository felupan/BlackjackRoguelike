namespace FR_PracticaFinal.Characters;

public abstract class Character
{
    public int InitialLives { get; protected set; }

    public abstract void Ultimate();
    public abstract void PlayUltimateSound();
}
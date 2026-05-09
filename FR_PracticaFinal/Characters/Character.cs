using FR_PracticaFinal.Interfaces;
using Raylib_cs;

namespace FR_PracticaFinal.Characters;

public abstract class Character
{
    public int InitialLives { get; protected set; }
    public IModifier? Modifier { get; protected set; }
    public Texture2D EffectPin { get; protected set; }
    public int CurrentRoundDuration { get; protected set; }
    public int ModifierRoundDuration { get; protected set; }
    public abstract void Ultimate();
    public abstract void PlayUltimateSound();
}
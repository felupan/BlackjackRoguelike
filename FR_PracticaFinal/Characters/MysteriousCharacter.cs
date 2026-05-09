using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Managers;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.Characters;

public class MysteriousCharacter : Character, IModifier
{
    private float timer;
    private bool activateTimer;
    private Sound ultimateSound;
    public bool IsExpired { get; private set; } = true;
    
    public MysteriousCharacter()
    {
        InitialLives = 3;
        CurrentRoundDuration = 0;
        ModifierRoundDuration = 3;
        Modifier = this;
        EffectPin = TextureManager.Instance.MysteriousEffectPin;
    }
    public override void Ultimate()
    {
        // Randomize dealers first two cards for 3 rounds
        CurrentRoundDuration += ModifierRoundDuration;
        IsExpired = false;
        PlayUltimateSound();
    }

    public override void PlayUltimateSound()
    {
        throw new NotImplementedException();
    }

    public void Update(BoardScene ctx)
    {
        throw new NotImplementedException();
    }

    public void ApplyModifier(BoardScene ctx)
    {
        OnTurnEnd();
        activateTimer = true;
    }

    public void OnTurnEnd()
    {
        CurrentRoundDuration--;
        if (CurrentRoundDuration <= 0)
        {
            IsExpired = true;
        }
    }

}
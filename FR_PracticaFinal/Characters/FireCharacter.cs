using FR_PracticaFinal.BattleStates;
using FR_PracticaFinal.Cards.EffectCards;
using FR_PracticaFinal.Enums;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Managers;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.Characters;

public class FireCharacter : Character, IModifier
{
    private Sound fireUltimate;
    private float timer;
    private bool activateTimer;
    public bool IsExpired { get; private set; } = true;
    public FireCharacter() : base()
    {
        Name = "Fire Joker";
        UltimateDesc = "Negate dealer hit for 2 rounds";
        InitialLives = 4;
        CurrentRoundDuration = 0;
        ModifierRoundDuration = 2;
        Modifier = this;
        EffectPin = TextureManager.Instance.FireEffectPin;
        Sprite = TextureManager.Instance.FireCharSprite;
        fireUltimate = Raylib.LoadSound("SFX/fireUltimateSound.ogg");
    }

    public override void Ultimate()
    {
        // Negate dealer hit for 2 rounds
        CurrentRoundDuration += ModifierRoundDuration;
        IsExpired = false;
        PlayUltimateSound();
    }

    public override void PlayUltimateSound()
    {
        AudioManager.Instance.PlaySound(fireUltimate, 0.7f);
    }

    public void Update(BoardScene ctx)
    {
        if (!activateTimer) return;
        timer += Raylib.GetFrameTime();

        if (!(timer >= 2f)) return;
        timer = 0;
        activateTimer = false;
        ctx.SetState(new Resolution());
    }

    public void ApplyModifier(BoardScene ctx)
    {
        OnTurnEnd();
        ctx.Dealer.RevealHiddenCard = true;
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
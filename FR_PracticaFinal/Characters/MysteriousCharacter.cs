using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Managers;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.Characters;

public class MysteriousCharacter : Character, IModifier
{
    private Random rng = new Random();
    private float timer;
    private bool activateTimer;
    private Sound ultimateSound;
    public bool IsExpired { get; private set; } = true;
    
    public MysteriousCharacter()
    {
        Name = "Mysterious Joker";
        UltimateDesc = "Randomize dealers first two cards for 3 rounds";
        InitialLives = 3;
        CurrentRoundDuration = 0;
        ModifierRoundDuration = 3;
        Modifier = this;
        EffectPin = TextureManager.Instance.MysteriousEffectPin;
        Sprite = TextureManager.Instance.MysteriousCharSprite;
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
        
    }

    public void Update(BoardScene ctx)
    {
        if (!activateTimer) return;

        timer += Raylib.GetFrameTime();
        
        if (!(timer >= 2f)) return;
        timer = 0;
        activateTimer = false;
    }

    public void ApplyModifier(BoardScene ctx)
    {
        OnTurnEnd();
        
        var hand = ctx.Dealer.Hand;
        Card.Ranks[] allRanks = Enum.GetValues<Card.Ranks>();
        Card.Suits[] allSuits = Enum.GetValues<Card.Suits>();
    
        if (hand.Cards.Count >= 2)
        {
            hand.RemoveCard(hand.Cards[0]);
            hand.RemoveCard(hand.Cards[0]);
            hand.AddCard(new NormalCard(allRanks[rng.Next(allRanks.Length)], allSuits[rng.Next(allSuits.Length)]));
            hand.AddCard(new NormalCard(allRanks[rng.Next(allRanks.Length)], allSuits[rng.Next(allSuits.Length)]));
        }
        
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
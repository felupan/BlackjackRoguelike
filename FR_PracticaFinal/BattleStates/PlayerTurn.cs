using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Scenes;
using FR_PracticaFinal.UIStates;
using Raylib_cs;

namespace FR_PracticaFinal.BattleStates;

public class PlayerTurn : IBattleState
{
    private Action _onBust;
    private Action _onBlackjack;
    private Action _onEffectCard;
    private bool blackjack;
    private float timer;
    
    public void Update(Scenes.BoardScene ctx)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.P))
        {
            ctx.Player.DebugUltimate();
        }
        
        if (!blackjack) return;
        timer += Raylib.GetFrameTime();
        if (timer >= 3)
        {
            blackjack = false;
            timer = 0f;
            PlayerStand(ctx);
        }
    }

    public void Enter(Scenes.BoardScene ctx)
    {
        if (ctx.CurrentDrawState is not BoardUI boardUI)
        {
            throw new Exception("PlayerTurn requires a BoardUIState");
        }

        _onBust = () => ctx.SetState(new Resolution());
        _onBlackjack = () =>
        {
            ctx.Player.Character.Ultimate();
            blackjack = true;
        };
        _onEffectCard = () =>
        {
            if (ctx.Player.Hand.TotalValue > Game.Instance.BustLimit)
            {
                ctx.SetState(new Resolution());
            }
            else if (ctx.Player.Hand.TotalValue == Game.Instance.BustLimit)
            {
                ctx.SetState(new DealerTurn());
            }
        };
        
        boardUI.OnPlayerHitClick += PlayerHit;
        boardUI.OnPlayerStandClick += PlayerStand;
        ctx.Player.OnPlayerBust += _onBust;
        ctx.Player.OnPlayerBlackjack += _onBlackjack;
        boardUI.OnEffectCardUsed += _onEffectCard;
        
        ctx.Player.CheckBlackjack();
    }

    public void Exit(Scenes.BoardScene ctx)
    {
        if (ctx.CurrentDrawState is not BoardUI boardUI)
        {
            throw new Exception("PlayerTurn requires a BoardUIState");
        }
        
        boardUI.OnPlayerHitClick -= PlayerHit;
        boardUI.OnPlayerStandClick -= PlayerStand;
        ctx.Player.OnPlayerBust -= _onBust;
        ctx.Player.OnPlayerBlackjack -= _onBlackjack;
        boardUI.OnEffectCardUsed -= _onEffectCard;
    }

    private void PlayerHit(Scenes.BoardScene ctx)
    {
        ctx.Player.Hit(ctx.Deck);
    }

    private void PlayerStand(Scenes.BoardScene ctx)
    {
        ctx.Player.Stand();
        ctx.SetState(new DealerTurn());
    }
}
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
    private bool blackjack;
    private float timer;
    
    public void Update(BoardScene ctx)
    {
        if (!blackjack) return;
        timer += Raylib.GetFrameTime();
        if (timer >= 3)
        {
            blackjack = false;
            timer = 0f;
            ctx.SetState(new DealerTurn());
        }
    }

    public void Enter(BoardScene ctx)
    {
        if (ctx.CurrentDrawState is not BoardUIState boardUI)
        {
            throw new Exception("PlayerTurn requires a BoardUIState");
        }

        _onBust = () => ctx.SetState(new Resolution());
        _onBlackjack = () =>
        {
            ctx.Player.Character.Ultimate();
            blackjack = true;
        };
        
        boardUI.OnPlayerHitClick += PlayerHit;
        boardUI.OnPlayerStandClick += PlayerStand;
        ctx.Player.OnPlayerBust += _onBust;
        ctx.Player.OnPlayerBlackjack += _onBlackjack;
    }

    public void Exit(BoardScene ctx)
    {
        if (ctx.CurrentDrawState is not BoardUIState boardUI)
        {
            throw new Exception("PlayerTurn requires a BoardUIState");
        }
        
        boardUI.OnPlayerHitClick -= PlayerHit;
        boardUI.OnPlayerStandClick -= PlayerStand;
        ctx.Player.OnPlayerBust -= _onBust;
        ctx.Player.OnPlayerBlackjack -= _onBlackjack;
    }

    private void PlayerHit(BoardScene ctx)
    {
        ctx.Player.Hit(ctx.Deck);
    }

    private void PlayerStand(BoardScene ctx)
    {
        ctx.Player.Stand();
        ctx.SetState(new DealerTurn());
    }
}
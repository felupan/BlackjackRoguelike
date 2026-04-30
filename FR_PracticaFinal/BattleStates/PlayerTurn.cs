using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Scenes;
using FR_PracticaFinal.UIStates;

namespace FR_PracticaFinal.BattleStates;

public class PlayerTurn : IBattleState
{
    private Action _onBust;
    private Action<Player> _onBlackjack;
    
    public void Update(BoardScene ctx)
    {
        
    }

    public void Enter(BoardScene ctx)
    {
        if (ctx.CurrentDrawState is not BoardUIState boardUI)
        {
            throw new Exception("PlayerTurn requires a BoardUIState");
        }

        _onBust = () => ctx.SetState(new Resolution());
        _onBlackjack = (player) =>
        {
            ctx.SetState(new DealerTurn());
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
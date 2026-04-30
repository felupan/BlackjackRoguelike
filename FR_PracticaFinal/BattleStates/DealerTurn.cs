using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.BattleStates;

public class DealerTurn : IBattleState
{
    private float _timer;
    private float _dealerDelay = 2f;
    private BoardScene _ctx;

    public void Update(BoardScene ctx)
    {
        if (!ctx.Dealer.RevealHiddenCard)
        {
            ctx.Dealer.RevealHiddenCard = true;
            AudioManager.Instance.PlayCardSound();
            return;
        }
        
        _timer += Raylib.GetFrameTime();

        if (!(_timer >= _dealerDelay)) return;
        
        _timer = 0;
        ctx.Dealer.Turn();
    }

    public void Enter(BoardScene ctx)
    {
        _ctx = ctx;
        ctx.Dealer.OnDealerBust += HandleEnd;
        ctx.Dealer.OnDealerStand += HandleEnd;
    }

    public void Exit(BoardScene ctx)
    {
        ctx.Dealer.OnDealerBust -= HandleEnd;
        ctx.Dealer.OnDealerStand -= HandleEnd;
    }

    private void HandleEnd()
    {
        _ctx.SetState(new Resolution());
    }
}
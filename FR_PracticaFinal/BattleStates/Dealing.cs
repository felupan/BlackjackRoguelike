using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.BattleStates;

public class Dealing : IBattleState
{
    private float _timer;
    private int _cardsDealt;

    public void Update(BoardScene ctx)
    {
        Game.Instance.BustLimit = 21;
        _timer += Raylib.GetFrameTime();
        if (_timer >= 1f && _cardsDealt < 4)
        {
            _timer = 0f;
            
            if (_cardsDealt % 2 == 0) ctx.Player.Hand.AddCard(ctx.Deck.TakeCard());
            else ctx.Dealer.Hand.AddCard(ctx.Deck.TakeCard());

            AudioManager.Instance.PlayCardSound();
            
            _cardsDealt++;

            if (_cardsDealt >= 4)
            {
                _cardsDealt = 0;
                ctx.Player.Turn();
                if (ctx.Player.CheckBlackjack())
                    ctx.SetState(new DealerTurn());
                else
                    ctx.SetState(new PlayerTurn());
            }
        }
    }

    public void Enter(BoardScene ctx)
    {
        ctx.Player.HasShield = false;
    }

    public void Exit(BoardScene ctx)
    {
        
    }
}
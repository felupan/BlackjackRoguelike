using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.BattleStates;

public class Resolution : IBattleState
{
    public void Enter(BoardScene ctx)
    {
        
    }

    public void Exit(BoardScene ctx)
    {
        
    }
    
    public void Update(BoardScene ctx)
    {
        if (!ctx.Dealer.RevealHiddenCard) ctx.Dealer.RevealHiddenCard = true;

        bool playerWon = DetermineWinner(ctx);
    
        if (playerWon)
        {
            ctx.Dealer.Strategy.OnRoundLost(ctx);
            if (CheckPlayerDeath(ctx.Dealer, ctx)) return;
        }
        else
        {
            ctx.Dealer.Strategy.OnRoundWon(ctx);
            if (!ctx.Player.HasShield && CheckPlayerDeath(ctx.Player, ctx)) return;
            ctx.Player.HasShield = false;
        }
    
        ctx.SetState(new Draft());
    }

    private bool DetermineWinner(BoardScene ctx)
    {
        if (!ctx.Player.HasStand) return false;
        if (!ctx.Dealer.HasStand) return true;
        return ctx.Player.Hand.TotalValue > ctx.Dealer.Hand.TotalValue;
    }
    
    private bool CheckPlayerDeath(Person person, BoardScene ctx)
    {
        if (person.RemoveLives())
        {
            ctx.SetState(new BattleEnd(person));
            return true;
        }
        return false;
    }
}
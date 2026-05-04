using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Scenes;

namespace FR_PracticaFinal.BattleStates;

public class Resolution : IBattleState
{
    private Person _deadPerson;

    private bool CheckPlayerDeath(Person person, BoardScene ctx)
    {
        if (person.RemoveLives())
        {
            ctx.SetState(new BattleEnd(person));
            return true;
        }
        return false;
    }
    
    public void Update(BoardScene ctx)
    {
        if (!ctx.Dealer.RevealHiddenCard) ctx.Dealer.RevealHiddenCard = true;
        
        if (!ctx.Player.HasStand)
        {
            //dealer won
            if (ctx.Player.HasShield)
            {
                ctx.SetState(new Draft());
                return;
            }
            if (CheckPlayerDeath(ctx.Player, ctx)) return;
            ctx.SetState(new Draft());
            return;
        }
        
        if (!ctx.Dealer.HasStand)
        {
            //player won
            if (CheckPlayerDeath(ctx.Dealer, ctx)) return;
            ctx.SetState(new Draft());
            return;
        }

        if (ctx.Player.Hand.TotalValue > ctx.Dealer.Hand.TotalValue)
        {
            // comprobar si muere
            if (CheckPlayerDeath(ctx.Dealer, ctx)) return;
        }
        else if (ctx.Player.Hand.TotalValue < ctx.Dealer.Hand.TotalValue)
        {
            // comprobar si muere
            if (ctx.Player.HasShield)
            {
                ctx.SetState(new Draft());
                return;
            }
            if (CheckPlayerDeath(ctx.Player, ctx)) return;
        }
        // empate
        ctx.SetState(new Draft());
    }

    public void Enter(BoardScene ctx)
    {
        
    }

    public void Exit(BoardScene ctx)
    {
        
    }
}
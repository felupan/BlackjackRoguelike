using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Persons.DealersStrategy;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.BattleStates;

public class BattleEnd : IBattleState
{
    private Person? _deadPerson;
    private float _dealerTimer;

    public BattleEnd(Person deadPerson)
    {
        _deadPerson = deadPerson;
    }
    public void Update(BoardScene ctx)
    {
        // change dealer or player defeated
        
        _dealerTimer += Raylib.GetFrameTime();
    
        if (_dealerTimer >= 3f) // 3 segundos
        {
            _dealerTimer = 0f;
        
            if (_deadPerson == ctx.Player)
            {
                // reproducir sonido game over
                Game.Instance.SetScene(new GameOverScene());
            }
            else
            {
                // reproducir sonido victoria
                // resetear para siguiente dealer
                _deadPerson = null;
                
                // cambiar dealer y reiniciar vidas al player
                ctx.Player.Lives = ctx.Player.MaxLives;
                Game.Instance.SetScene(new BoardScene(ctx.Player, DealerFactory.CreateRandom()));
            }
        }
    }

    public void Enter(BoardScene ctx)
    {
        
    }

    public void Exit(BoardScene ctx)
    {
        
    }
}
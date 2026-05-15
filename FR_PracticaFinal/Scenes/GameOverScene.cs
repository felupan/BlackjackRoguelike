using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Persons.DealersStrategy;
using FR_PracticaFinal.UIStates;
using Raylib_cs;

namespace FR_PracticaFinal.Scenes;

public class GameOverScene : IScene
{
    private float _timer;
    public GameOverUI CurrentDrawState { get; private set; }

    public void Enter()
    {
        CurrentDrawState = new GameOverUI();
        CurrentDrawState.Enter(this);
    }

    public void Exit()
    {
        Game.Instance.GameScore = 0;
        CurrentDrawState.Exit(this);
    }

    public void Update()
    {
        _timer += Raylib.GetFrameTime();

        if (_timer >= 6f)
        {
            Game.Instance.SetScene(new MainMenu());
        }
    }

    public void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.DarkGreen);
        CurrentDrawState.Draw(this);
        Raylib.EndDrawing();
    }
}
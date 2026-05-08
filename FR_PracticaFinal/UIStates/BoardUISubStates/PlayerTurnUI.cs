using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.UIStates.BoardUISubStates;

public class PlayerTurnUI : IBoardUISubState
{
    private bool _ultimateActivated = false;
    private float _ultimateTimer = 0f;
    public void Enter(BoardScene scene)
    {
        scene.CurrentDrawState.PlayerInputsActive = true;
        scene.Player.OnPlayerBlackjack += OnUltimateActivated;
    }

    public void Exit(BoardScene scene)
    {
        scene.CurrentDrawState.PlayerInputsActive = false;
        scene.Player.OnPlayerBlackjack -= OnUltimateActivated;
    }

    public void Draw(BoardScene scene)
    {
        PlayUltimateAnimation();
    }

    public void Unload()
    {
        
    }
    
    private void OnUltimateActivated()
    {
        _ultimateActivated = true;
        _ultimateTimer = 0f;
    }

    private void PlayUltimateAnimation()
    {
        if (!_ultimateActivated) return;
    
        _ultimateTimer += Raylib.GetFrameTime();
        if (_ultimateTimer >= 2f)
        {
            _ultimateActivated = false;
            _ultimateTimer = 0f;
            return;
        }
    
        Raylib.DrawRectangle(0, 0, Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), new Color(255, 0, 0, 100));
        string text = "ULTIMATE ACTIVATED";
        int fontSize = 50;
        int textWidth = Raylib.MeasureText(text, fontSize);
        Raylib.DrawText(text, Raylib.GetScreenWidth() / 2 - textWidth / 2, Raylib.GetScreenHeight() / 2 - fontSize / 2, fontSize, Color.White);
    }
}
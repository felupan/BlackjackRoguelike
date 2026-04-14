using System.Numerics;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Persons;
using Raylib_cs;

namespace FR_PracticaFinal.Scenes;

public class BoardScene : IScene
{
    public enum BoardState
    {
        Draft,
        Dealing,
        PlayerTurn,
        DealerTurn,
        Resolution,
        BattleEnd,
    }

    private BoardState _currentState = BoardState.Draft;

    private Person _deadPerson;
    public Player Player { get; private set; }
    public Dealer Dealer { get; private set; }
    private readonly Deck _deck = new Deck(2);
    
    private float _dealerTimer = 0f;
    private float _timer = 0f;
    private int _cardsDealt;

    private Rectangle hitRect;
    private Rectangle standRect;

    public BoardScene(Player player, Dealer dealer)
    {
        Player = player;
        Dealer = dealer;
    }

    public void Init()
    {
        hitRect = new Rectangle(Raylib.GetScreenWidth() / 2f + 400f, 450, 80, 30);
        standRect = new Rectangle(Raylib.GetScreenWidth() / 2f + 400f, 500, 80, 30);
        Dealer.OnDealerStand += SetState;
        Dealer.OnDealerBust += SetState;
    }

    private void SetState(BoardState newState)
    {
        _currentState = newState;
    }
    
    public void Update()
    {
        switch (_currentState)
        {
            case BoardState.Draft: UpdateDraft(); break;
            case BoardState.Dealing: UpdateDealing(); break;
            case BoardState.PlayerTurn: UpdatePlayerTurn(); break;
            case BoardState.DealerTurn: UpdateDealerTurn(2f); break;
            case BoardState.Resolution: UpdateResolution(); break;
            case BoardState.BattleEnd: UpdateBattleEnd(); break;
        }
    }

    private void UpdateDraft()
    {
        Player.ClearHand();
        Dealer.ClearHand();
        Dealer.RevealHiddenCard = false;
        _timer += Raylib.GetFrameTime();

        if (_timer >= 1f)
        {
            _timer = 1f;
            _currentState = BoardState.Dealing;
        }
    }

    private void UpdateDealing()
    {
        Game.Instance.BustLimit = 21;
        _timer += Raylib.GetFrameTime();
        if (_timer >= 1f && _cardsDealt < 4)
        {
            _timer = 0f;
            
            if (_cardsDealt % 2 == 0) Player.Hand.AddCard(_deck.TakeCard());
            else Dealer.Hand.AddCard(_deck.TakeCard());

            UIManager.Instance.PlayCardSound();
            
            _cardsDealt++;

            if (_cardsDealt >= 4)
            {
                _cardsDealt = 0;
                Player.Turn();
                _currentState = BoardState.PlayerTurn;    
            }
        }
    }

    private void UpdatePlayerTurn()
    {
        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            Vector2 mousePos = Raylib.GetMousePosition();

            if (Raylib.CheckCollisionPointRec(mousePos, hitRect))
            {
                Player.Hit(_deck);
                UIManager.Instance.PlayCardSound();
                if (Player.Hand.TotalValue > Game.Instance.BustLimit)
                {
                    _currentState = BoardState.Resolution;
                }
            }

            if (!Raylib.CheckCollisionPointRec(mousePos, standRect)) return;
            Player.Stand();
            _currentState = BoardState.DealerTurn;
        }
    }

    private void UpdateDealerTurn(float dealerDelay)
    {
        if (!Dealer.RevealHiddenCard)
        {
            Dealer.RevealHiddenCard = true;
            UIManager.Instance.PlayCardSound();
            return;
        }
        
        _dealerTimer += Raylib.GetFrameTime();

        if (!(_dealerTimer >= dealerDelay)) return;
        
        _dealerTimer = 0;
        Dealer.Turn();
    }

    private void UpdateResolution()
    {
        if (!Dealer.RevealHiddenCard) Dealer.RevealHiddenCard = true;

        if (!Player.HasStand)
        {
            //dealer won
            if (Player.RemoveLives())
            {
                _deadPerson = Player;
                _currentState = BoardState.BattleEnd;
                return;
            }
            _currentState = BoardState.Draft;
            return;
        }
        
        if (!Dealer.HasStand)
        {
            //player won
            if (Dealer.RemoveLives())
            {
                _deadPerson = Dealer;
                _currentState = BoardState.BattleEnd;
                return;
            }
            _currentState = BoardState.Draft;
            return;
        }

        if (Player.Hand.TotalValue > Dealer.Hand.TotalValue)
        {
            // comprobar si muere
            if (Dealer.RemoveLives())
            {
                _deadPerson = Dealer;
                _currentState = BoardState.BattleEnd;
                return;
            }
        }
        else if (Player.Hand.TotalValue < Dealer.Hand.TotalValue)
        {
            // comprobar si muere
            if (Player.RemoveLives())
            {
                _deadPerson = Player;
                _currentState = BoardState.BattleEnd;
                return;
            }
        }
        // empate

        _currentState = BoardState.Draft;
    }
    
    private void UpdateBattleEnd()
    {
        // change dealer or player defeated
        
        _dealerTimer += Raylib.GetFrameTime();
    
        if (_dealerTimer >= 3f) // 3 segundos
        {
            _dealerTimer = 0f;
        
            if (_deadPerson == Player)
            {
                // reproducir sonido game over
                Game.Instance.SetScene(new GameOverScene());
            }
            else
            {
                // reproducir sonido victoria
                // resetear para siguiente dealer
                _deadPerson = null;
                
                // cambiar dealer
                Game.Instance.SetScene(new BoardScene(new Player(Game.Instance.SelectedCharacter),new Dealer(_deck)));
            }
        }
    }
    
    public void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.DarkGreen);
        UIManager.Instance.ShowHand(Player.Hand, new Vector2(0,400), 4, false,2f, true);
        UIManager.Instance.ShowHand(Dealer.Hand, new Vector2(0,100), 4, !Dealer.RevealHiddenCard,1.8f, true);
        UIManager.Instance.DrawButton(hitRect, "HIT");
        UIManager.Instance.DrawButton(standRect, "STAND");
        UIManager.Instance.DrawDeck(new Vector2(900, 150), 0.1f, _deck,1.5f);
        Raylib.DrawText($"Player Lives: {Player.Lives}", 100, 600, 30, Color.Black);
        Raylib.DrawText($"Dealer Lives: {Dealer.Lives}", 100, 200, 30, Color.Black);
        Raylib.DrawText($"Total Value: {Player.Hand.TotalValue}", 630, 600, 20, Color.Black);
        if (!Dealer.RevealHiddenCard && Dealer.Hand.Cards.Count != 0) 
            Raylib.DrawText($"Dealer Value: {Dealer.Hand.TotalValue - Dealer.Hand.Cards[0].NumericalValue}", 630, 300, 20, Color.Black);
        else 
            Raylib.DrawText($"Dealer Value: {Dealer.Hand.TotalValue}", 630, 300, 20, Color.Black);

        // switch (_currentState)
        // {
        //     case BoardState.Resolution
        // }
        Raylib.EndDrawing();
    }
}
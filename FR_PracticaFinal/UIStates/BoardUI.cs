using System.Numerics;
using FR_PracticaFinal.BattleStates;
using FR_PracticaFinal.Cards.EffectCards;
using FR_PracticaFinal.Enums;
using FR_PracticaFinal.Hands;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Managers;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Scenes;
using FR_PracticaFinal.UIStates.BoardUISubStates;
using Raylib_cs;

namespace FR_PracticaFinal.UIStates;

public class BoardUI : IUIState
{
    public bool PlayerInputsActive { get; set; }
    private IBoardUISubState CurrentSubState { get; set; } = new DraftUI();
    
    private Rectangle hitRect;
    private Rectangle standRect;
    
    private static Dictionary<int, float> specialHandPunchScales = new Dictionary<int, float>();
    private static Dictionary<int, float> specialHandPunchRotations = new Dictionary<int, float>();

    private Sound _hoverSound;
    
    private EffectCard hoveredCard;
    private Vector2 hoveredCardPos;
    
    private EffectCard selectedCard;
    private Vector2 selectedCardPos;
    
    private bool _selectingCardToDiscard = false;
    private BoardScene boardScene;
    public event Action<EffectCard> OnEffectCardUsed;
    public event Action<BoardScene> OnPlayerHitClick, OnPlayerStandClick;
    
    public void Enter(IScene scene)
    {
        if (scene is not Scenes.BoardScene boardScene)
        {
            throw new Exception("BoardUIState requires a BoardScene");
        }
        this.boardScene = boardScene;
        
        hitRect = new Rectangle(Raylib.GetScreenWidth() / 2f + 400f, 450, 80, 30);
        standRect = new Rectangle(Raylib.GetScreenWidth() / 2f + 400f, 500, 80, 30);
        
        for (int i = 0; i < 4; i++)
        {
            specialHandPunchScales[i] = 1f;
            specialHandPunchRotations[i] = 0f;
        }
        
        boardScene.OnStateChange += OnStateChange;
        DiscardCard.OnDiscardCardActivated += () => _selectingCardToDiscard = true;
        UIDrawer.OnEffectCardHovered += SetHoveredCard;
        UIDrawer.OnEffectCardClicked += SetSelectedCard;
        UIDrawer.OnCardUsed += ActivateSelectedCardEffect;
        CurrentSubState?.Enter(boardScene);
    }
    
    public void Exit(IScene scene)
    {
        selectedCard = null;
        if (scene is not BoardScene boardScene) return;
        boardScene.OnStateChange -= OnStateChange;
        UIDrawer.OnEffectCardHovered -= SetHoveredCard;
        UIDrawer.OnEffectCardClicked -= SetSelectedCard;
        UIDrawer.OnCardUsed -= ActivateSelectedCardEffect;
        CurrentSubState?.Exit(boardScene);
    }

    private void OnStateChange(IBattleState newState, BoardScene boardScene)
    {
        CurrentSubState?.Exit(boardScene);
        CurrentSubState = newState switch
        {
            Draft => new DraftUI(),
            BattleEnd => new BattleEndUI(),
            PlayerTurn => new PlayerTurnUI(),
            _ => null
        };
        CurrentSubState?.Enter(boardScene);
    }

    public void Draw(IScene scene)
    {
        if (scene is not Scenes.BoardScene boardScene)
        {
            throw new Exception("BoardUIState requires a BoardScene");
        }
        
        Raylib.DrawTexture(TextureManager.Instance.BackgroundImage,0,3,Color.White);
        UIDrawer.ShowHand(boardScene.Dealer.Hand, new Vector2(0,100), 4, !boardScene.Dealer.RevealHiddenCard,1.8f, true);
        UIDrawer.DrawButton(hitRect, "HIT", 20);
        UIDrawer.DrawButton(standRect, "STAND", 20);
        UIDrawer.DrawDeck(new Vector2(900, 150), 0.1f, boardScene.Deck,1.5f);
        
        DrawDealerInfo();
        DrawPlayerInfo();
        
        UIDrawer.DrawTextWithOutline($"Bust Limit:\n{Game.Instance.BustLimit}", 1100, 300, 20, 2, Color.Black, Color.White);
        UIDrawer.DrawTextWithOutline($"Ante: {Game.Instance.GameScore}", 1100, 350, 20, 2, Color.Black, Color.Yellow);
        CheckPlayerInputs(scene);
        
        CurrentSubState?.Draw(boardScene);
    }
    
    private void CheckPlayerInputs(IScene scene)
    {
        if (!PlayerInputsActive) return;
        
        if (scene is not BoardScene boardScene)
        {
            throw new Exception("BoardUIState requires a BoardScene");
        }
        
        if (!Raylib.IsMouseButtonPressed(MouseButton.Left)) return;
        Vector2 mousePos = Raylib.GetMousePosition();

        if (Raylib.CheckCollisionPointRec(mousePos, hitRect))
        {
            OnPlayerHitClick?.Invoke(boardScene);
        }

        if (Raylib.CheckCollisionPointRec(mousePos, standRect))
        {
            OnPlayerStandClick?.Invoke(boardScene);
        }
    }

    private void SetHoveredCard(EffectCard card, Vector2 pos)
    {
        hoveredCard = card;
        hoveredCardPos = pos;
    }

    private void SetSelectedCard(EffectCard card, Vector2 pos)
    {
        selectedCard = card;
        selectedCardPos = pos;
    }

    private void ActivateSelectedCardEffect()
    {
        OnEffectCardUsed?.Invoke(selectedCard);
        selectedCard = null;
    }

    private void DrawDealerInfo()
    {
        int leftCornerX = 1000;
        int livesY = 40;
        UIDrawer.DrawTextWithOutline($"Dealer Lives: {boardScene.Dealer.Lives}", leftCornerX, livesY, 30, 2, Color.Black, Color.White);
        UIDrawer.DrawTextWithOutline($"{boardScene.Dealer.Strategy.Name}", leftCornerX, livesY + 30, 20, 2, Color.Black, Color.Yellow);
        
        
        var modifier = boardScene.Player.Character.Modifier;
        if (modifier != null && !modifier.IsExpired)
        {
            UIDrawer.ShowEffectPin(boardScene.Player.Character.EffectPin, new Vector2(leftCornerX,livesY + 70), boardScene,0.5f);
        }
        
        if (!boardScene.Dealer.RevealHiddenCard && boardScene.Dealer.Hand.Cards.Count != 0)
        {
            int extra = 0;
            if (boardScene.Dealer.Hand.Cards[0].Rank == Card.Ranks.As)
            {
                extra = 10;
            }
            UIDrawer.DrawTextWithOutline($"Dealer Value: {boardScene.Dealer.Hand.TotalValue - boardScene.Dealer.Hand.Cards[0].NumericalValue - extra}", 630, 300, 20, 2, Color.Black, Color.White);
        }
        else 
            UIDrawer.DrawTextWithOutline($"Dealer Value: {boardScene.Dealer.Hand.TotalValue}", 630, 300, 20, 2, Color.Black, Color.White);

    }

    private void DrawPlayerInfo()
    {
        UIDrawer.DrawSpecialHand(new Vector2(100, 70), boardScene.Player.SpecialHand, specialHandPunchScales, specialHandPunchRotations, 1.5f);
        if (!UIDrawer.AnyCardHovered) hoveredCard = null;
        
        if (hoveredCard != null) UIDrawer.DrawCardTooltip(hoveredCard, hoveredCardPos, 1.5f);
        if (selectedCard != null) UIDrawer.DrawCardOptions(selectedCard, selectedCardPos);

        int leftCornerX = 1000;
        int livesY = 650;
        UIDrawer.DrawTextWithOutline($"Player Lives: {boardScene.Player.Lives}", leftCornerX, livesY, 30,2, Color.Black, Color.White);
        UIDrawer.DrawTextWithOutline($"{boardScene.Player.Character.Name}", leftCornerX, livesY - 30, 20,2, Color.Black, Color.SkyBlue);
        
        UIDrawer.DrawTextWithOutline($"Total Value: {boardScene.Player.Hand.TotalValue}", 630, 600, 20, 2, Color.Black, Color.White);
        
        if (_selectingCardToDiscard)
        {
            string text = "Select a Card to Discard";
            int textFontSize = 50;
            int textWidth = Raylib.MeasureText(text, textFontSize);
            int centerX = Raylib.GetScreenWidth() / 2;
            UIDrawer.DrawSelectionOverlay();
            UIDrawer.DrawTextWithOutline(text, centerX - textWidth/2, 200, textFontSize, 4, Color.Black, Color.White);
        }
        UIDrawer.ShowHand(boardScene.Player.Hand, new Vector2(0,400), 4, false,2f, true,
            card =>
            {
                if (_selectingCardToDiscard)
                {
                    boardScene.Player.Hand.RemoveCard(card);
                    _selectingCardToDiscard = false;
                }
            });
    }
}
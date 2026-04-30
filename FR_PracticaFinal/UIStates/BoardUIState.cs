using System.Numerics;
using FR_PracticaFinal.BattleStates;
using FR_PracticaFinal.Cards.EffectCards;
using FR_PracticaFinal.Enums;
using FR_PracticaFinal.Hands;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.UIStates;

public class BoardUIState : IUIState
{
    public Rectangle HitRect { get; private set; }
    public Rectangle StandRect { get; private set; }
    private Texture2D _spritesheet;
    private Texture2D _effectCardsSheet;
    private Texture2D _backCard;

    private Dictionary<int, float> _effectCardsScale = new Dictionary<int, float>();
    private List<EffectCard> _draftCards = new List<EffectCard>();
    
    public event Action<BoardScene> OnPlayerHitClick, OnPlayerStandClick;
    public event Action<EffectCardsType> OnEffectCardSelectedDraft;
    
    public void Enter(IScene scene)
    {
        if (scene is not BoardScene boardScene)
        {
            throw new Exception("BoardUIState requires a BoardScene");
        }

        if (boardScene.CurrentState is Draft draft)
        {
            draft.OnDraft += OnDraftingEnter;
        }
        
        HitRect = new Rectangle(Raylib.GetScreenWidth() / 2f + 400f, 450, 80, 30);
        StandRect = new Rectangle(Raylib.GetScreenWidth() / 2f + 400f, 500, 80, 30);
        _spritesheet = Raylib.LoadTexture("cards_spritesheet.png");
        _backCard = Raylib.LoadTexture("back_card_sprite.png");
        _effectCardsSheet = Raylib.LoadTexture("effectCards.png");
        
    }
    
    public void Draw(IScene scene)
    {
        if (scene is not BoardScene boardScene)
        {
            throw new Exception("BoardUIState requires a BoardScene");
        }
        
        ShowHand(boardScene.Player.Hand, new Vector2(0,400), 4, false,2f, true);
        ShowHand(boardScene.Dealer.Hand, new Vector2(0,100), 4, !boardScene.Dealer.RevealHiddenCard,1.8f, true);
        DrawButton(HitRect, "HIT");
        DrawButton(StandRect, "STAND");
        DrawDeck(new Vector2(900, 150), 0.1f, boardScene.Deck,1.5f);
        
        Raylib.DrawText($"Player Lives: {boardScene.Player.Lives}", 100, 600, 30, Color.Black);
        Raylib.DrawText($"Current State: {boardScene.CurrentState}", 10, 100, 10, Color.Black);
        Raylib.DrawText($"Dealer Lives: {boardScene.Dealer.Lives}", 100, 200, 30, Color.Black);
        Raylib.DrawText($"Total Value: {boardScene.Player.Hand.TotalValue}", 630, 600, 20, Color.Black);
        if (!boardScene.Dealer.RevealHiddenCard && boardScene.Dealer.Hand.Cards.Count != 0)
        {
            int extra = 0;
            if (boardScene.Dealer.Hand.Cards[0].Rank == Card.Ranks.As)
            {
                extra = 10;
            }
            Raylib.DrawText($"Dealer Value: {boardScene.Dealer.Hand.TotalValue - boardScene.Dealer.Hand.Cards[0].NumericalValue - extra}", 630, 300, 20, Color.Black);
        }
        else 
            Raylib.DrawText($"Dealer Value: {boardScene.Dealer.Hand.TotalValue}", 630, 300, 20, Color.Black);
        
        CheckPlayerInputs(scene);
        if (boardScene.CurrentState is Draft draft)
        {
            DrawDraftState();
        }
    }

    #region General_Draws
    private void CheckPlayerInputs(IScene scene)
    {
        if (scene is not BoardScene boardScene)
        {
            throw new Exception("BoardUIState requires a BoardScene");
        }
        
        if (!Raylib.IsMouseButtonPressed(MouseButton.Left)) return;
        Vector2 mousePos = Raylib.GetMousePosition();

        if (Raylib.CheckCollisionPointRec(mousePos, HitRect))
        {
            OnPlayerHitClick?.Invoke(boardScene);
        }

        if (Raylib.CheckCollisionPointRec(mousePos, StandRect))
        {
            OnPlayerStandClick?.Invoke(boardScene);
        }
    }
    
    private void DrawCard(NormalCard card, Vector2 pos, float scale = 1f)
    {
        Rectangle sourceRect = new Rectangle(((int)card.Rank - 1) * 56, (int)card.Suit * 80, 56, 80);
        Rectangle destRect = new Rectangle(pos.X, pos.Y, 56 * scale, 80 * scale);
        Raylib.DrawTexturePro(_spritesheet, sourceRect, destRect, Vector2.Zero, 0f, Color.White);
    }

    private void DrawCardBack(Vector2 pos, float scale = 1f)
    {
        Rectangle sourceRect = new Rectangle(0, 0, _backCard.Width, _backCard.Height);
        Rectangle destRect = new Rectangle(pos.X, pos.Y, 56 * scale, 80 * scale);
        Raylib.DrawTexturePro(_backCard, sourceRect, destRect, Vector2.Zero, 0f, Color.White);
    }

    private void ShowHand(Hand normalHand, Vector2 pos, int horizontalCardLimit, bool hideFirst, float scale = 1f, bool isCenter = false)
    {
        int cardsCounter = 0;
        float offsetX = 36f;
        float offsetY = 60f;
        int counterX = 0;
        int counterY = 0;
        int limitCounter = 0;
        float handCenterX = (Raylib.GetScreenWidth() / 2f) - ((56f - offsetX) * (horizontalCardLimit - 1) * scale) + 56f; ;
        if (isCenter) pos.X = handCenterX;
        foreach (var card in normalHand.Cards)
        {
            if (hideFirst && cardsCounter == 0)
                DrawCardBack(new Vector2(pos.X, pos.Y), scale);
            else
                DrawCard(card, new Vector2(pos.X + (offsetX * counterX), pos.Y + (offsetY * counterY)), scale);
            
            if (limitCounter < horizontalCardLimit - 1)
            {
                limitCounter++;
                counterX++;
            }
            else
            {
                limitCounter = 0;
                counterX = 0;
                counterY++;
            }

            cardsCounter++;
        }
    }

    private void DrawButton(Rectangle rect, string label)
    {
        int fontSize = 20;
        int textWidth = Raylib.MeasureText(label, fontSize);
        Vector2 mousePos = Raylib.GetMousePosition();
        bool isHovered = Raylib.CheckCollisionPointRec(mousePos, rect);
        
        Color color = isHovered ? Color.LightGray : Color.White;
        Raylib.DrawRectangleRec(rect, color);
        Raylib.DrawText(label, ((int)rect.Width / 2)  + (int)rect.X - (textWidth / 2) , ((int)rect.Height / 2) + (int)rect.Y - (fontSize / 2), fontSize, Color.Black);
    }

    private void DrawDeck(Vector2 pos, float cardsOffset, Deck deck, float scale = 1f)
    {
        for (int i = 0; i < deck.Count; i++)
        {
            Vector2 nextCardPos = new Vector2(pos.X + cardsOffset * i, pos.Y + cardsOffset * i);
            DrawCardBack(nextCardPos, scale);
        }
    }
    #endregion
    
    private void OnDraftingEnter(List<EffectCardsType> cardTypes)
    {
        _draftCards.Clear();
        _effectCardsScale.Clear();
        for (int i = 0; i < cardTypes.Count; i++)
        {
            _draftCards.Add(EffectCardsFactory.Create(cardTypes[i]));
            _effectCardsScale[i] = 3f;
        }
    }

    private void DrawDraftState()
    {
        Raylib.DrawRectangle(0,0,Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), new Color(40, 40, 40, 150));
        const float spacing = 300f;
        float centerX = Raylib.GetScreenWidth() / 2f;
        
        for (var i = 0; i < _draftCards.Count; i++)
        {
            EffectCard card = _draftCards[i];
            float posX = centerX + (i - 1) * spacing;
            DrawEffectCard(card.Type, new Vector2(posX, Raylib.GetScreenHeight() / 2f), _effectCardsScale[i]);
            
            string cardName = card.CardName;
            int nameFontSize = 40;
            int cardNameWidth = Raylib.MeasureText(cardName, nameFontSize);
            DrawTextWithOutline(cardName, (int)posX - cardNameWidth / 2, 180, nameFontSize, 4, Color.Black, Color.White);
            
            string cardDesc = card.Description;
            int descFontSize = 20;
            
            string[] lines = cardDesc.Split('\n');
            for (int j = 0; j < lines.Length; j++)
            {
                int cardDescWidth = Raylib.MeasureText(lines[j], descFontSize);
                DrawTextWithOutline(lines[j], (int)posX - cardDescWidth / 2, 500 + j * descFontSize, descFontSize, 2,Color.Black, Color.White);
            }
        }
    }

    private void DrawTextWithOutline(string text, int x, int y, int fontSize, int thickness, Color outsideC, Color textColor)
    {
        Raylib.DrawText(text, x + thickness, y + thickness, fontSize, outsideC);
        Raylib.DrawText(text, x - thickness, y + thickness, fontSize, outsideC);
        Raylib.DrawText(text, x + thickness, y - thickness, fontSize, outsideC);
        Raylib.DrawText(text, x - thickness, y - thickness, fontSize, outsideC);
        Raylib.DrawText(text, x, y, fontSize, textColor);
    }

    private void CheckPlayerEffectCardSelection()
    {
        
    }
    
    private void DrawSpecialHand(Vector2 pos, SpecialHand hand, float scale = 1f)
    {
        
    }
    
    private void DrawEffectCard(EffectCardsType card, Vector2 pos, float scale)
    {
        const float baseWidth = 56f;
        const float baseHeight = 80f;
        
        Rectangle sourceRect = new Rectangle((int)card * 56, 0, 56, 80);
        Rectangle destRect = new Rectangle(pos.X, pos.Y, baseWidth * scale, baseHeight * scale);
        Vector2 origin = new Vector2(baseWidth * scale / 2f, baseHeight * scale / 2f);
        Raylib.DrawTexturePro(_effectCardsSheet, sourceRect, destRect, origin, 0f, Color.White);
    }

    public void Exit(IScene scene)
    {
        Raylib.UnloadTexture(_spritesheet);
        Raylib.UnloadTexture(_backCard);
        Raylib.UnloadTexture(_effectCardsSheet);

        if (scene is not BoardScene boardScene) return;
        
        if (boardScene.CurrentState is Draft draft)
        {
            draft.OnDraft -= OnDraftingEnter;
        }

    }
}
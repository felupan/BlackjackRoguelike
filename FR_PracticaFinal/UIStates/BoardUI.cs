using System.Numerics;
using FR_PracticaFinal.BattleStates;
using FR_PracticaFinal.Cards.EffectCards;
using FR_PracticaFinal.Enums;
using FR_PracticaFinal.Hands;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Persons;
using FR_PracticaFinal.Scenes;
using FR_PracticaFinal.UIStates.BoardUISubStates;
using Raylib_cs;

namespace FR_PracticaFinal.UIStates;

public class BoardUI : IUIState
{
    public IBoardUISubState? CurrentSubState { get; private set; }
    public Rectangle HitRect { get; private set; }
    public Rectangle StandRect { get; private set; }
    private Texture2D _spritesheet;
    private Texture2D _effectCardsSheet;
    private Texture2D _backCard;
    private Texture2D _specialHandHolder;
    private Texture2D _backgroundImage;
    private Texture2D _cardSideDesc;

    private Sound _hoverSound;

    private Dictionary<int, float> _effectCardsScale = new Dictionary<int, float>();
    private Dictionary<int, float> _specialHandPunchScales = new Dictionary<int, float>();
    private Dictionary<int, float> _specialHandPunchRotations = new Dictionary<int, float>();
    private List<EffectCard> _draftCards = new List<EffectCard>();
    private Draft _currentDraft;
    
    private EffectCard? _hoveredCard;
    private Vector2 _hoveredCardPos;
    
    private EffectCard _selectedCard;
    private Vector2 _selectedCardPos;
    
    private bool _ultimateActivated = false;
    private float _ultimateTimer = 0f;
    
    private bool _selectingCardToDiscard = false;

    private float initialDraftCardsScale = 3f;
    private Random rng = new Random();
    public event Action OnEffectCardUsed;

    public event Action<Scenes.BoardScene> OnPlayerHitClick, OnPlayerStandClick;
    public event Action<EffectCard> OnEffectCardSelectedDraft;
    
    public void Enter(IScene scene)
    {
        if (scene is not Scenes.BoardScene boardScene)
        {
            throw new Exception("BoardUIState requires a BoardScene");
        }

        if (boardScene.CurrentState is Draft draft)
        {
            _currentDraft = draft;
            _currentDraft.OnDraft += OnDraftingEnter;
        }
        
        HitRect = new Rectangle(Raylib.GetScreenWidth() / 2f + 400f, 450, 80, 30);
        StandRect = new Rectangle(Raylib.GetScreenWidth() / 2f + 400f, 500, 80, 30);
        //_spritesheet = Raylib.LoadTexture("Sprites/cards_spritesheet.png");
        _spritesheet = Raylib.LoadTexture("Sprites/cards_spritesheet.png");
        _backCard = Raylib.LoadTexture("Sprites/back_card_sprite.png");
        _effectCardsSheet = Raylib.LoadTexture("Sprites/effectCards.png");
        //_specialHandHolder = Raylib.LoadTexture("Sprites/specialHandHolder.png");
        _specialHandHolder = Raylib.LoadTexture("Sprites/cardHolder.png");
        _backgroundImage = Raylib.LoadTexture("Sprites/blackjackTableBackground.png");
        _cardSideDesc = Raylib.LoadTexture("Sprites/cardDescSide.png");
        
        for (int i = 0; i < 4; i++)
        {
            _specialHandPunchScales[i] = 1f;
            _specialHandPunchRotations[i] = 0f;
        }
        
        boardScene.OnStateChange += OnStateChange;
        DiscardCard.OnDiscardCardActivated += () => _selectingCardToDiscard = true;
        boardScene.Player.OnPlayerBlackjack += OnUltimateActivated;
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

    private void OnStateChange(IBattleState newState, BoardScene boardScene)
    {
        CurrentSubState?.Exit(boardScene);
        CurrentSubState = newState switch
        {
            Draft => new DraftUI(),
            BattleEnd => new BattleEndUI(),
            _ => null
        };
        CurrentSubState?.Enter(boardScene);
        
        if (newState is not Draft draft) return;
        _currentDraft.OnDraft -= OnDraftingEnter;
        _currentDraft = draft;
        _currentDraft.OnDraft += OnDraftingEnter;
    }

    public void Draw(IScene scene)
    {
        if (scene is not Scenes.BoardScene boardScene)
        {
            throw new Exception("BoardUIState requires a BoardScene");
        }
        
        Raylib.DrawTexture(_backgroundImage,0,3,Color.White);
        ShowHand(boardScene.Dealer.Hand, new Vector2(0,100), 4, !boardScene.Dealer.RevealHiddenCard,1.8f, true);
        DrawButton(HitRect, "HIT");
        DrawButton(StandRect, "STAND");
        DrawDeck(new Vector2(900, 150), 0.1f, boardScene.Deck,1.5f);
        DrawSpecialHand(new Vector2(100, 70), boardScene.Player.SpecialHand, 1.5f);
        if (_hoveredCard != null)
        {
            DrawCardTooltip(_hoveredCard, _hoveredCardPos, 1.5f);
        }
        if (_selectedCard != null)
        {
            DrawCardOptions(boardScene);
        }
        
        DrawTextWithOutline($"Player Lives: {boardScene.Player.Lives}", 550, 650, 30,2, Color.Black, Color.White);
        DrawTextWithOutline($"Dealer Lives: {boardScene.Dealer.Lives}", 550, 40, 30, 2, Color.Black, Color.White);
        DrawTextWithOutline($"Total Value: {boardScene.Player.Hand.TotalValue}", 630, 600, 20, 2, Color.Black, Color.White);
        DrawTextWithOutline($"Bust Limit:\n{Game.Instance.BustLimit}", 1100, 300, 20, 2, Color.Black, Color.White);
        if (!boardScene.Dealer.RevealHiddenCard && boardScene.Dealer.Hand.Cards.Count != 0)
        {
            int extra = 0;
            if (boardScene.Dealer.Hand.Cards[0].Rank == Card.Ranks.As)
            {
                extra = 10;
            }
            DrawTextWithOutline($"Dealer Value: {boardScene.Dealer.Hand.TotalValue - boardScene.Dealer.Hand.Cards[0].NumericalValue - extra}", 630, 300, 20, 2, Color.Black, Color.White);
        }
        else 
            DrawTextWithOutline($"Dealer Value: {boardScene.Dealer.Hand.TotalValue}", 630, 300, 20, 2, Color.Black, Color.White);
        
        CheckPlayerInputs(scene);
        if (_selectingCardToDiscard)
        {
            string text = "Select a Card to Discard";
            int textFontSize = 50;
            int textWidth = Raylib.MeasureText(text, textFontSize);
            int centerX = Raylib.GetScreenWidth() / 2;
            DrawSelectionOverlay();
            DrawTextWithOutline(text, centerX - textWidth/2, 200, textFontSize, 4, Color.Black, Color.White);
        }
        ShowHand(boardScene.Player.Hand, new Vector2(0,400), 4, false,2f, true, true);
        
        if (boardScene.CurrentState is Draft draft)
        {
            DrawDraftState();
        }
        
        PlayUltimateAnimation();
    }

    #region General_Draws
    private void CheckPlayerInputs(IScene scene)
    {
        if (_selectingCardToDiscard) return;
        
        if (scene is not Scenes.BoardScene boardScene)
        {
            throw new Exception("BoardUIState requires a BoardScene");
        }
        
        if (!Raylib.IsMouseButtonPressed(MouseButton.Left)) return;
        Vector2 mousePos = Raylib.GetMousePosition();

        if (Raylib.CheckCollisionPointRec(mousePos, HitRect))
        {
            OnPlayerHitClick?.Invoke(boardScene);
            _selectedCard = null;
        }

        if (Raylib.CheckCollisionPointRec(mousePos, StandRect))
        {
            OnPlayerStandClick?.Invoke(boardScene);
            _selectedCard = null;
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

    private void ShowHand(Hand normalHand, Vector2 pos, int horizontalCardLimit, bool hideFirst, float scale = 1f, bool isCenter = false, bool interactable = false)
    {
        int cardsCounter = 0;
        float offsetX = 36f;
        float offsetY = 60f;
        int counterX = 0;
        int counterY = 0;
        int limitCounter = 0;
        float handCenterX = (Raylib.GetScreenWidth() / 2f) - ((56f - offsetX) * (horizontalCardLimit - 1) * scale) + 56f;
        if (isCenter) pos.X = handCenterX;
        
        Vector2 mousePos = Raylib.GetMousePosition();
        
        foreach (var card in normalHand.Cards.ToList())
        {
            bool isLast = cardsCounter == normalHand.Cards.Count - 1;
            float rectWidth = isLast ? 56 * scale : offsetX * scale;
            Vector2 cardPos = new Vector2(pos.X + (offsetX * counterX), pos.Y + (offsetY * counterY));
            Rectangle cardRect = new Rectangle(cardPos.X, cardPos.Y, rectWidth, 80 * scale);
            
            if (interactable && _selectingCardToDiscard && Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                if (Raylib.CheckCollisionPointRec(mousePos, cardRect))
                {
                    normalHand.RemoveCard(card);
                    _selectingCardToDiscard = false;
                }
            }
            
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
    
    private void DrawSelectionOverlay()
    {
        Raylib.DrawRectangle(0, 0, Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), new Color(40, 40, 40, 150));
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
            _effectCardsScale[i] = initialDraftCardsScale;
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
            float posY = Raylib.GetScreenHeight() / 2f;
            
            Rectangle cardRect = new Rectangle(posX - (56 * _effectCardsScale[i] / 2f), posY - (80 * _effectCardsScale[i] / 2f), 56 * _effectCardsScale[i], 80 * _effectCardsScale[i]);

            Vector2 mousePos = Raylib.GetMousePosition();
            bool isHovered = Raylib.CheckCollisionPointRec(mousePos, cardRect);
            float targetScale = isHovered ? initialDraftCardsScale + 0.3f : initialDraftCardsScale;
            _effectCardsScale[i] = Raymath.Lerp(_effectCardsScale[i], targetScale, Raylib.GetFrameTime() * 10f);
            DrawEffectCard(card.Type, new Vector2(posX, posY), _effectCardsScale[i], 0f);
            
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
            
            CheckPlayerEffectCardSelection(card, new Vector2(posX, posY), _effectCardsScale[i]);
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

    private void CheckPlayerEffectCardSelection(EffectCard card, Vector2 pos, float scale)
    {
        if (!Raylib.IsMouseButtonPressed(MouseButton.Left)) return;
        Vector2 mousePos = Raylib.GetMousePosition();
        
        Rectangle rect = new Rectangle(pos.X - (56 * scale) / 2f, pos.Y - (80 * scale) / 2f, 56 * scale, 80 * scale);
        if (Raylib.CheckCollisionPointRec(mousePos, rect))
        {
            OnEffectCardSelectedDraft?.Invoke(card);
        }
    }
    
    private void DrawSpecialHand(Vector2 pos, SpecialHand hand, float scale = 1f)
    {
        // Special Hand Holder tiene 100px de ancho y 400px de largo
        // Cada carta tiene 80px de largo
        // Dejamos un espacio de 20px entre carta y carta
        Vector2 mousePos = Raylib.GetMousePosition();
        bool anyHovered = false;
        Rectangle source = new Rectangle(0,0, 100, 400);
        Rectangle dest = new Rectangle(pos.X, pos.Y, 100 * scale, 400 * scale);
        Raylib.DrawTexturePro(_specialHandHolder, source, dest, Vector2.Zero, 0f, Color.White);
        float centerX = pos.X + (100 * scale / 2f) - 1;
        for (int i = 0; i < hand.Cards.Count; i++)
        {
            float centerY = pos.Y + (70 * scale) + (88 * scale * i);
            Rectangle cardRect = new Rectangle(centerX - (56 * scale / 2f), centerY - (80 * scale / 2f), 56 * scale, 80 * scale);
            
            bool isHovered = Raylib.CheckCollisionPointRec(mousePos, cardRect);

            if (isHovered)
            {
                _hoveredCard = hand.Cards[i];
                _hoveredCardPos = new Vector2(centerX, centerY);
                anyHovered = true;

                if (Raylib.IsMouseButtonPressed(MouseButton.Left))
                {
                    _selectedCard = hand.Cards[i];
                    _selectedCardPos = new Vector2(centerX, centerY);
                    _specialHandPunchScales[i] = scale + 0.8f;
                    _specialHandPunchRotations[i] = rng.Next(-15, 15);
                }
            }
            float targetScale = isHovered ? scale + 0.3f : scale - 0.2f;
            _specialHandPunchScales[i] = Raymath.Lerp(_specialHandPunchScales[i], targetScale, Raylib.GetFrameTime() * 15f);
            _specialHandPunchRotations[i] = Raymath.Lerp(_specialHandPunchRotations[i], 0f, Raylib.GetFrameTime() * 15f);
            
            DrawEffectCard(hand.Cards[i].Type, new Vector2(centerX, centerY), _specialHandPunchScales[i], _specialHandPunchRotations[i]);
        }

        if (!anyHovered) _hoveredCard = null;
    }
    
    private void DrawCardOptions(Scenes.BoardScene boardScene)
    {
        Rectangle useRect = new Rectangle(_selectedCardPos.X + 60, _selectedCardPos.Y - 30, 60, 25);
        Rectangle discardRect = new Rectangle(_selectedCardPos.X + 60, _selectedCardPos.Y + 10, 60, 25);
    
        DrawButton(useRect, "USE");
        DrawButton(discardRect, "DISCARD");
    
        if (!Raylib.IsMouseButtonPressed(MouseButton.Left)) return;
        Vector2 mousePos = Raylib.GetMousePosition();
    
        if (Raylib.CheckCollisionPointRec(mousePos, useRect))
        {
            if (boardScene.CurrentState is PlayerTurn)
            {
                Console.WriteLine($"Cartas en mano: {boardScene.Player.SpecialHand.Cards.Count}");
                Console.WriteLine($"Carta seleccionada: {_selectedCard.CardName}");
                _selectedCard.ApplyEffect();
                boardScene.Player.SpecialHand.UseCard(_selectedCard);
                _selectedCard = null;
                OnEffectCardUsed?.Invoke();
            }
        }
    
        if (Raylib.CheckCollisionPointRec(mousePos, discardRect))
        {
            boardScene.Player.SpecialHand.RemoveCard(_selectedCard);
            _selectedCard = null;
        }
    }

    private void DrawCardTooltip(EffectCard card, Vector2 pos, float scale)
    {
        string[] lines = card.Description.Split('\n');
        int descFontSize = 18;
        int nameFontSize = 25;
        int maxWidth = 0;
        int padding = 10;
        foreach (string line in lines)
        {
            int measureText = Raylib.MeasureText(line, descFontSize);
            if (measureText > maxWidth) maxWidth = measureText;
        }

        int nameWidth = Raylib.MeasureText(card.CardName, nameFontSize);
        int rectWidth = Math.Max(maxWidth, nameWidth);
        int lineHeight = descFontSize + padding;
        int rectHeight = lines.Length * lineHeight + nameFontSize + padding;

        float posX = pos.X + 40 * scale;
        float centerY = pos.Y - rectHeight / 2f;
        float centerX = posX + (rectWidth * scale) /2f;

        Rectangle source = new Rectangle(0, 0, _cardSideDesc.Width, _cardSideDesc.Height);
        Rectangle dest = new Rectangle(posX, centerY, rectWidth * scale, rectHeight);
        Raylib.DrawTexturePro(_cardSideDesc, source, dest, Vector2.Zero, 0f, Color.White);
        
        DrawTextWithOutline(card.CardName, (int)centerX - nameWidth / 2, (int)centerY + padding, nameFontSize, 2, Color.Black,Color.White);
        //Raylib.DrawText(card.CardName, (int)centerX - nameWidth / 2, (int)centerY + padding, nameFontSize, Color.Black);
        
        for (int i = 0; i < lines.Length; i++)
        {
            DrawTextWithOutline(lines[i], (int)centerX - Raylib.MeasureText(lines[i], descFontSize) / 2, (int)centerY + nameFontSize + padding + i * lineHeight, descFontSize, 1,Color.Black, Color.White);
            //Raylib.DrawText(lines[i], (int)centerX - Raylib.MeasureText(lines[i], descFontSize) / 2, (int)centerY + nameFontSize + padding + i * lineHeight, descFontSize, Color.Black);
        }
    }
    
    private void DrawEffectCard(EffectCardsType card, Vector2 pos, float scale, float rotation)
    {
        const float baseWidth = 56f;
        const float baseHeight = 80f;
        
        Rectangle sourceRect = new Rectangle((int)card * 56, 0, 56, 80);
        Rectangle destRect = new Rectangle(pos.X, pos.Y, baseWidth * scale, baseHeight * scale);
        Vector2 origin = new Vector2(baseWidth * scale / 2f, baseHeight * scale / 2f);
        Raylib.DrawTexturePro(_effectCardsSheet, sourceRect, destRect, origin, rotation, Color.White);
    }

    public void Exit(IScene scene)
    {
        Raylib.UnloadTexture(_spritesheet);
        Raylib.UnloadTexture(_backCard);
        Raylib.UnloadTexture(_effectCardsSheet);
        Raylib.UnloadTexture(_specialHandHolder);
        Raylib.UnloadTexture(_cardSideDesc);
        Raylib.UnloadTexture(_backgroundImage);
        
        _currentDraft.OnDraft -= OnDraftingEnter;
        _selectedCard = null;
    }
}
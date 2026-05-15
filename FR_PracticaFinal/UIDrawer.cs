using System.Numerics;
using FR_PracticaFinal.BattleStates;
using FR_PracticaFinal.Enums;
using FR_PracticaFinal.Hands;
using FR_PracticaFinal.Managers;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal;

public static class UIDrawer
{
    private static Random rng = new Random();
    public static bool AnyCardHovered { get; private set; }
    
    public static event Action<EffectCard, Vector2> OnEffectCardHovered;
    public static event Action<EffectCard, Vector2> OnEffectCardClicked;
    public static event Action OnCardUsed;
    public static event Action OnCardDiscarded;
    
    public static void DrawCard(NormalCard card, Vector2 pos, float scale = 1f)
    {
        Rectangle sourceRect = new Rectangle(((int)card.Rank - 1) * 56, (int)card.Suit * 80, 56, 80);
        Rectangle destRect = new Rectangle(pos.X, pos.Y, 56 * scale, 80 * scale);
        Raylib.DrawTexturePro(TextureManager.Instance.Spritesheet, sourceRect, destRect, Vector2.Zero, 0f, Color.White);
    }

    public static void DrawCardBack(Vector2 pos, float scale = 1f)
    {
        Texture2D backCard = TextureManager.Instance.BackCard;
        Rectangle sourceRect = new Rectangle(0, 0, backCard.Width, backCard.Height);
        Rectangle destRect = new Rectangle(pos.X, pos.Y, 56 * scale, 80 * scale);
        Raylib.DrawTexturePro(backCard, sourceRect, destRect, Vector2.Zero, 0f, Color.White);
    }

    public static void ShowHand(Hand normalHand, Vector2 pos, int horizontalCardLimit, bool hideFirst, float scale = 1f, bool isCenter = false, Action<NormalCard>? onCardClick = null)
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
            
            
            if (onCardClick != null && Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                if (Raylib.CheckCollisionPointRec(mousePos, cardRect))
                {
                    onCardClick?.Invoke(card);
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
    
    public static void DrawSelectionOverlay()
    {
        Raylib.DrawRectangle(0, 0, Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), new Color(40, 40, 40, 150));
    }

    public static void DrawButton(Rectangle rect, string label, int fontSize)
    {
        int textWidth = Raylib.MeasureText(label, fontSize);
        Vector2 mousePos = Raylib.GetMousePosition();
        bool isHovered = Raylib.CheckCollisionPointRec(mousePos, rect);
        
        Color color = isHovered ? Color.LightGray : Color.White;
        Raylib.DrawRectangleRec(rect, color);
        Raylib.DrawText(label, ((int)rect.Width / 2)  + (int)rect.X - (textWidth / 2) , ((int)rect.Height / 2) + (int)rect.Y - (fontSize / 2), fontSize, Color.Black);
    }

    public static void DrawDeck(Vector2 pos, float cardsOffset, Deck deck, float scale = 1.2f)
    {
        int maxDeckCount = 52 * deck.NumberOfDecks;
        int cardsCounter = 0;
        for (int i = 0; i < deck.Count; i++)
        {
            Vector2 nextCardPos = new Vector2(pos.X + cardsOffset * i, pos.Y + cardsOffset * i);
            DrawCardBack(nextCardPos, scale);
            cardsCounter++;
        }
        DrawTextWithOutline($"{cardsCounter}/{maxDeckCount}", (int)pos.X, (int)pos.Y -20, 20, 2, Color.Black, Color.White);
    }
    
    public static void DrawEffectCard(EffectCardsType card, Vector2 pos, float scale, float rotation)
    {
        const float baseWidth = 56f;
        const float baseHeight = 80f;
        
        Rectangle sourceRect = new Rectangle((int)card * 56, 0, 56, 80);
        Rectangle destRect = new Rectangle(pos.X, pos.Y, baseWidth * scale, baseHeight * scale);
        Vector2 origin = new Vector2(baseWidth * scale / 2f, baseHeight * scale / 2f);
        Raylib.DrawTexturePro(TextureManager.Instance.EffectCardsSheet, sourceRect, destRect, origin, rotation, Color.White);
    }
    
    public static void DrawTextWithOutline(string text, int x, int y, int fontSize, int thickness, Color outsideC, Color textColor)
    {
        Raylib.DrawText(text, x + thickness, y + thickness, fontSize, outsideC);
        Raylib.DrawText(text, x - thickness, y + thickness, fontSize, outsideC);
        Raylib.DrawText(text, x + thickness, y - thickness, fontSize, outsideC);
        Raylib.DrawText(text, x - thickness, y - thickness, fontSize, outsideC);
        Raylib.DrawText(text, x, y, fontSize, textColor);
    }
    
    public static void DrawSpecialHand(Vector2 pos, SpecialHand hand, Dictionary<int, float> punchScales, Dictionary<int, float> punchRotations, float scale = 1f)
    {
        Vector2 mousePos = Raylib.GetMousePosition();
        AnyCardHovered = false;
        
        Rectangle source = new Rectangle(0,0, 100, 400);
        Rectangle dest = new Rectangle(pos.X, pos.Y, 100 * scale, 400 * scale);
        
        Raylib.DrawTexturePro(TextureManager.Instance.SpecialHandHolder, source, dest, Vector2.Zero, 0f, Color.White);
        float centerX = pos.X + (100 * scale / 2f) - 1;
        for (int i = 0; i < hand.Cards.Count; i++)
        {
            float centerY = pos.Y + (70 * scale) + (88 * scale * i);
            Rectangle cardRect = new Rectangle(centerX - (56 * scale / 2f), centerY - (80 * scale / 2f), 56 * scale, 80 * scale);
            
            bool isHovered = Raylib.CheckCollisionPointRec(mousePos, cardRect);

            if (isHovered)
            {
                OnEffectCardHovered?.Invoke(hand.Cards[i], new Vector2(centerX, centerY));
                AnyCardHovered = true;

                if (Raylib.IsMouseButtonPressed(MouseButton.Left))
                {
                    OnEffectCardClicked?.Invoke(hand.Cards[i], new Vector2(centerX, centerY));
                    punchScales[i] = scale + 0.8f;
                    punchRotations[i] = rng.Next(-15, 15);
                }
            }
            float targetScale = isHovered ? scale + 0.3f : scale - 0.2f;
            punchScales[i] = Raymath.Lerp(punchScales[i], targetScale, Raylib.GetFrameTime() * 15f);
            punchRotations[i] = Raymath.Lerp(punchRotations[i], 0f, Raylib.GetFrameTime() * 15f);
            
            DrawEffectCard(hand.Cards[i].Type, new Vector2(centerX, centerY), punchScales[i], punchRotations[i]);
        }
    }
    
    public static void DrawCardOptions(EffectCard selectedCard, Vector2 selectedCardPos)
    {
        Rectangle useRect = new Rectangle(selectedCardPos.X + 60, selectedCardPos.Y - 30, 60, 25);
        Rectangle discardRect = new Rectangle(selectedCardPos.X + 60, selectedCardPos.Y + 10, 80, 25);
    
        DrawButton(useRect, "USE", 20);
        DrawButton(discardRect, "DISCARD", 15);
    
        if (!Raylib.IsMouseButtonPressed(MouseButton.Left)) return;
        Vector2 mousePos = Raylib.GetMousePosition();
    
        if (Raylib.CheckCollisionPointRec(mousePos, useRect))
        {
            OnCardUsed?.Invoke();
        }
    
        if (Raylib.CheckCollisionPointRec(mousePos, discardRect))
        {
            OnCardDiscarded?.Invoke();
        }
    }

    public static void DrawCardTooltip(EffectCard card, Vector2 pos, float scale)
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

        Texture2D sideDesc = TextureManager.Instance.CardSideDesc;
        Rectangle source = new Rectangle(0, 0, sideDesc.Width, sideDesc.Height);
        Rectangle dest = new Rectangle(posX, centerY, rectWidth * scale, rectHeight);
        Raylib.DrawTexturePro(sideDesc, source, dest, Vector2.Zero, 0f, Color.White);
        
        DrawTextWithOutline(card.CardName, (int)centerX - nameWidth / 2, (int)centerY + padding, nameFontSize, 2, Color.Black,Color.White);
        
        for (int i = 0; i < lines.Length; i++)
        {
            DrawTextWithOutline(lines[i], (int)centerX - Raylib.MeasureText(lines[i], descFontSize) / 2, (int)centerY + nameFontSize + padding + i * lineHeight, descFontSize, 1,Color.Black, Color.White);
        }
    }

    public static void ShowEffectPin(Texture2D texture, Vector2 pos, BoardScene ctx, float scale)
    {
        Rectangle source = new Rectangle(0, 0, texture.Width, texture.Height);
        Rectangle dest = new Rectangle(pos.X, pos.Y, texture.Width * scale, texture.Height * scale);
        
        Raylib.DrawTexturePro(texture, source, dest, Vector2.Zero, 0f, Color.White);
        DrawTextWithOutline($"{ctx.Player.Character.CurrentRoundDuration}", (int)(pos.X + texture.Width * scale), (int)(pos.Y + texture.Height * scale), 6, 1, Color.Black, Color.White);
    }
}
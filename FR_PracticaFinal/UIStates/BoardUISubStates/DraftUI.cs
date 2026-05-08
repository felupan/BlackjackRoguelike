using System.Numerics;
using FR_PracticaFinal.BattleStates;
using FR_PracticaFinal.Cards.EffectCards;
using FR_PracticaFinal.Enums;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;
using Raylib_cs;

namespace FR_PracticaFinal.UIStates.BoardUISubStates;

public class DraftUI : IBoardUISubState
{
    private float initialDraftCardsScale = 3f;
    private Dictionary<int, float> effectCardsScale = new Dictionary<int, float>();
    private List<EffectCard> draftCards = new List<EffectCard>();

    public void Enter(BoardScene scene)
    {
        DraftMediator.OnDraftAvailable += OnDraftingEnter;
    }

    public void Exit(BoardScene scene)
    {
        DraftMediator.OnDraftAvailable -= OnDraftingEnter;
        Unload();
    }

    public void Draw(BoardScene scene)
    {
        DrawDraftState();
    }

    public void Unload()
    {
        
    }
    
    private void OnDraftingEnter(List<EffectCardsType> cardTypes)
    {
        draftCards.Clear();
        effectCardsScale.Clear();
        for (int i = 0; i < cardTypes.Count; i++)
        {
            draftCards.Add(EffectCardsFactory.Create(cardTypes[i]));
            effectCardsScale[i] = initialDraftCardsScale;
        }
    }
    
    private void DrawDraftState()
    {
        Raylib.DrawRectangle(0,0,Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), new Raylib_cs.Color(40, 40, 40, 150));
        const float spacing = 300f;
        float centerX = Raylib.GetScreenWidth() / 2f;
        
        for (var i = 0; i < draftCards.Count; i++)
        {
            EffectCard card = draftCards[i];
            float posX = centerX + (i - 1) * spacing;
            float posY = Raylib.GetScreenHeight() / 2f;
            
            Rectangle cardRect = new Rectangle(posX - (56 * effectCardsScale[i] / 2f), posY - (80 * effectCardsScale[i] / 2f), 56 * effectCardsScale[i], 80 * effectCardsScale[i]);

            Vector2 mousePos = Raylib.GetMousePosition();
            bool isHovered = Raylib.CheckCollisionPointRec(mousePos, cardRect);
            float targetScale = isHovered ? initialDraftCardsScale + 0.3f : initialDraftCardsScale;
            effectCardsScale[i] = Raymath.Lerp(effectCardsScale[i], targetScale, Raylib.GetFrameTime() * 10f);
            UIDrawer.DrawEffectCard(card.Type, new Vector2(posX, posY), effectCardsScale[i], 0f);
            
            string cardName = card.CardName;
            int nameFontSize = 40;
            int cardNameWidth = Raylib.MeasureText(cardName, nameFontSize);
            UIDrawer.DrawTextWithOutline(cardName, (int)posX - cardNameWidth / 2, 180, nameFontSize, 4, Color.Black, Color.White);
            
            string cardDesc = card.Description;
            int descFontSize = 20;
            
            string[] lines = cardDesc.Split('\n');
            for (int j = 0; j < lines.Length; j++)
            {
                int cardDescWidth = Raylib.MeasureText(lines[j], descFontSize);
                UIDrawer.DrawTextWithOutline(lines[j], (int)posX - cardDescWidth / 2, 500 + j * descFontSize, descFontSize, 2,Color.Black, Color.White);
            }
            
            CheckPlayerEffectCardSelection(card, new Vector2(posX, posY), effectCardsScale[i]);
        }
    }
    private void CheckPlayerEffectCardSelection(EffectCard card, Vector2 pos, float scale)
    {
        if (!Raylib.IsMouseButtonPressed(MouseButton.Left)) return;
        Vector2 mousePos = Raylib.GetMousePosition();
        
        Rectangle rect = new Rectangle(pos.X - (56 * scale) / 2f, pos.Y - (80 * scale) / 2f, 56 * scale, 80 * scale);
        if (Raylib.CheckCollisionPointRec(mousePos, rect))
        {
            DraftMediator.NotifyCardSelected(card);
        }
    }
}
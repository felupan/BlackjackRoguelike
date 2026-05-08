using FR_PracticaFinal.Cards.EffectCards;
using FR_PracticaFinal.Enums;
using FR_PracticaFinal.Interfaces;
using FR_PracticaFinal.Scenes;
using FR_PracticaFinal.UIStates.BoardUISubStates;
using Raylib_cs;

namespace FR_PracticaFinal.BattleStates;

public class Draft : IBattleState
{
    private Random rng = new Random();
    private EffectCard selectedCard;
    private bool _cardSelected;
    private bool _hasSentDraft;
    public List<EffectCardsType> SelectableEffectCardsTypes { get; private set; } = new List<EffectCardsType>();
    
    public void Update(BoardScene ctx)
    {
        if (!_hasSentDraft)
        {
            DraftMediator.NotifyDraftAvailable(SelectableEffectCardsTypes);
            _hasSentDraft = true;
        }
        
        if (!_cardSelected) return;
        
        SelectableEffectCardsTypes.Clear();
        ctx.Player.SpecialHand.AddCard(selectedCard);
        ctx.SetState(new Dealing());
    }

    public void Enter(BoardScene ctx)
    {
        ctx.Player.ClearHand();
        ctx.Dealer.ClearHand();
        ctx.Dealer.RevealHiddenCard = false;
        _hasSentDraft = false;
        _cardSelected = false;
        
        DraftMediator.OnCardSelected += GetSelectedCard;
        
        EffectCardsType[] allTypes = Enum.GetValues<EffectCardsType>();
        for (int i = 0; i < 3; i++)
        {
            EffectCardsType randomCardType = allTypes[rng.Next(allTypes.Length)];
            while (SelectableEffectCardsTypes.Contains(randomCardType))
            {
                randomCardType = allTypes[rng.Next(allTypes.Length)];
            }
            
            SelectableEffectCardsTypes.Add(randomCardType);
        }
    }

    private void GetSelectedCard(EffectCard card)
    {
        selectedCard = card;
        _cardSelected = true;
    }
    
    public void Exit(BoardScene ctx)
    {
        _cardSelected = false;
        DraftMediator.OnCardSelected -= GetSelectedCard;
    }
}
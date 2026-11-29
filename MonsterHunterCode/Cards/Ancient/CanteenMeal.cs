using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MonsterHunter.MonsterHunterCode.Cards.Meal;
using MonsterHunter.MonsterHunterCode.Commands;
using MonsterHunter.MonsterHunterCode.Powers.Meal;

namespace MonsterHunter.MonsterHunterCode.Cards.Ancient;

public class CanteenMeal() : MonsterHunterCard(0, CardType.Power, CardRarity.Ancient, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<MeatMealPower>(),
        HoverTipFactory.FromPower<VegetableMealPower>(),
        HoverTipFactory.FromPower<FishMealPower>()
    ];
    
    private static IReadOnlyList<IChoosable> Meals => [
        ModelDb.Card<MeatMeal>(),
        ModelDb.Card<VegetableMeal>(),
        ModelDb.Card<FishMeal>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is null)
            return;
        
        var mealList = await MonsterHunterCardSelectCmd.FromChooseACardScreen(choiceContext,
            Meals.Select(c => CombatState.CreateCard((CardModel)c, cardPlay.Player)).ToList(), cardPlay.Player);
        if (mealList == null)
            return;
        
        await ((IChoosable)mealList).OnChosen(choiceContext);
        
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }
    
    public interface IChoosable
    {
        Task OnChosen(PlayerChoiceContext choiceContext);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
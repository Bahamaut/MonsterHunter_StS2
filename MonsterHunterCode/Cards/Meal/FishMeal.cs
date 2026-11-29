using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MonsterHunter.MonsterHunterCode.Cards.Ancient;
using MonsterHunter.MonsterHunterCode.Powers.Meal;

namespace MonsterHunter.MonsterHunterCode.Cards.Meal;

public class FishMeal() 
    : MonsterHunterCard(-1, CardType.None, CardRarity.None, TargetType.Self), CanteenMeal.IChoosable
{
    public override int MaxUpgradeLevel => 0;

    public override bool CanBeGeneratedInCombat => false;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<FishMealPower>(1M)];

    public async Task OnChosen(PlayerChoiceContext choiceContext)
    {
        await PowerCmd.Apply<FishMealPower>(choiceContext, Owner.Creature,
            DynamicVars.Power<FishMealPower>().BaseValue, Owner.Creature, this);
    }
}
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;

namespace MonsterHunter.MonsterHunterCode.Powers.Meal;

public class MeatMealPower : MonsterHunterPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(6M)];

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        await CreatureCmd.Heal(Owner, Amount*DynamicVars.Heal.BaseValue);
    }
}
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
namespace MonsterHunter.MonsterHunterCode.Powers.Meal;

public class VegetableMealPower : MonsterHunterPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override Decimal ModifyHandDraw(Player player, Decimal count)
    {
        if (Owner.Player?.PlayerCombatState is null)
            return count;
        
        return player != Owner.Player ? count : count + Amount;
    }
}
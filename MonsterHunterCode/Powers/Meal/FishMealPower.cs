using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace MonsterHunter.MonsterHunterCode.Powers.Meal;

public class FishMealPower : MonsterHunterPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner.Player?.PlayerCombatState == null || player != Owner.Player || Owner.Player.PlayerCombatState.TurnNumber % 2 == 0)
            return;
        
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner.Player);
    }
}
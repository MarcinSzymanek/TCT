using System.Collections.Generic;
using Core.Abilities;
using GridEngine.UI.Abilities;

namespace GridEngine.UI.Tooltips
{
    public static class TooltipHelper
    {
        public static TooltipData CreateTooltipData(Ability ability)
        {
            Dictionary<string, string> stats = new Dictionary<string, string>();
            stats["Targetting"] = $"{ability.TargettingMode}";
            stats["Range"] = $"{ability.MinRange} -  {ability.MaxRange}";
            if (ability is IAttack attack)
            {
                stats["To Hit"] = $"{attack.ToHitBonus}";
                stats["Damage"] = $"{attack.MinDamage} - {attack.MaxDamage}";
            } 
            TooltipData data = new TooltipData(ability.Name, "", ability.Description, stats);
            return data;
        }
    }
}
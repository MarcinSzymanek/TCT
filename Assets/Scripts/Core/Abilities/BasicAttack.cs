using Core.ObjectTemplates;
using GridEngine.UI.Abilities;

namespace Core.Abilities
{
    public class BasicAttack : Ability, IAttack
    {
        private WeaponObject weapon;
        public BasicAttack(WeaponObject weapon)
        {
            this.weapon = weapon;
        }
        public override string Name { get => $"{weapon.name}: attack"; }
        public override string Description { get => ""; }
        public override int MinRange { get => weapon.minRange; }
        public override int MaxRange { get => weapon.maxRange; }
        public int MinDamage { get => weapon.minDamage; }
        public int MaxDamage { get => weapon.maxDamage; }
        public int ToHitBonus { get => weapon.toHitBonus; }

        public override TargettingRules TargettingRules
        {
            get => TargettingRules.TargetUnit;
        }

        public override TargettingMode TargettingMode
        {
            get => TargettingMode.SingleTarget;
        }
        
        public override EgibleTargets EgibleTargets {get =>  EgibleTargets.Enemies;}
    
    }
}

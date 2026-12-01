using System.Collections.Generic;
using Core.Abilities;
using Core.ObjectTemplates;

namespace GridEngine.Core
{
    public class Weapon : Item, IWeapon
    {
        public Weapon(WeaponObject data) 
        {
            Name = data.name;
            Description = data.description;
            IsTwoHanded = data.isTwoHanded;
            MinRange = data.minRange;
            MaxRange = data.maxRange;
            MinDamage = data.minDamage;
            MaxDamage = data.maxDamage;
            IsMelee = MinRange < 2;
            if(data.abilities != null) Abilities = new List<Ability>(data.abilities);
            else Abilities = new List<Ability>();
            Abilities.Add(new BasicAttack(data));
        }
        
        public bool IsTwoHanded { get; }
        public bool IsMelee { get; }
        public int MinRange { get; }
        public int MaxRange { get; }
        public int MinDamage { get; }
        public int MaxDamage { get; }
        public List<Ability> Abilities { get; }
    }
}
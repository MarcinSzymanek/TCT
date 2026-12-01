using System.Collections.Generic;
using Core.Abilities;

namespace GridEngine.Core
{
    public class Item
    {
        public EquipmentSlot slot { get; }
        public string Name { get; protected set; }
        public string Description { get; protected set; }
    }

    public interface IWeapon
    {
        bool IsTwoHanded { get; }
        bool IsMelee { get; }
        string Name { get; }
        public int MinRange { get; }
        public int MaxRange { get; }
        int MinDamage { get; }
        int MaxDamage { get; }
        List<Ability> Abilities { get; }
    }
}
using System.Collections.Generic;
using System.Drawing;
using Core.Abilities;
using GridEngine.Core;
using UnityEngine;

namespace Core.ObjectTemplates
{
    [CreateAssetMenu(fileName = "WeaponObject", menuName = "Scriptable Objects/WeaponObject")]
    public class WeaponObject : ScriptableObject
    {
        public new string name;
        public new string description ;
        /// <summary>
        /// Whether the weapon is ranged or melee
        /// </summary>
        public WeaponType weaponType;
        /// <summary>
        /// Whether this is a default weapon coming with the unit. Default weapons do not go to inventory or drop - they're there when the unit has no other weapon equipped
        /// </summary>
        public bool isDefault;
        public bool isTwoHanded;

        /// <summary>
        /// Damage range of the weapon
        /// </summary>
        public int minDamage;
        public int maxDamage;
        /// <summary>
        /// Tile range of the weapon
        /// </summary>
        public int minRange;
        public int maxRange;

        /// <summary>
        /// How many points of armor is unaffected by this weapon's basic attacks
        /// </summary>
        public int armorPenetration;
        public int toHitBonus;
        public int defenseBonus;

        public List<Ability> abilities;

        public Image equipmentIcon;

    }

    public enum WeaponType
    {
        Melee,
        Ranged
    }
}
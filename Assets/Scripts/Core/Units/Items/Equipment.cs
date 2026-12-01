using System;
using System.Collections.Generic;
using Core.ObjectTemplates;
using JetBrains.Annotations;
using UnityEngine;

namespace GridEngine.Core
{
    // Represents individual units equipment
    public class Equipment : MonoBehaviour
    {
        Dictionary<EquipmentSlot, Item> equippedSlots = new Dictionary<EquipmentSlot , Item>();
        public WeaponObject defaultWeapon;
        public Item[] startingItems;
        void Awake()
        {
            // Null-init all equipment slots
            foreach (EquipmentSlot slot in Enum.GetValues(typeof(EquipmentSlot)))
            {
                equippedSlots[slot] = null;
            }

            if (startingItems != null && startingItems.Length > 0)
            {
                foreach (Item item in startingItems)
                {
                    Equip(item.slot, item);
                }
            }
            if (equippedSlots[EquipmentSlot.MainHand] == null && defaultWeapon != null)
            {
                equippedSlots[EquipmentSlot.MainHand] = new Weapon(defaultWeapon);
            }
        }
        
        [CanBeNull]
        Item EquippedAt(EquipmentSlot slot)
        {
            return equippedSlots[slot];
        }

        public Weapon GetWeapon()
        {
            return EquippedAt(EquipmentSlot.MainHand) as Weapon;
        }
        
        /// <summary>
        /// Equip a piece of equipment. If slot was occupied, return the previous item
        /// </summary>
        /// <param name="slot"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        [CanBeNull]
        public Item Equip(EquipmentSlot slot, Item item)
        {
            Item? equippedItem = Unequip(slot);
            if (item is IWeapon weapon && weapon.IsTwoHanded)
            {
                equippedSlots[EquipmentSlot.MainHand] = item;
                equippedSlots[EquipmentSlot.OffHand] = item;
                return equippedItem;
            }
            equippedSlots[slot] = equippedItem;
            return equippedItem;
        }

        public AttackStats GetAttackStats()
        {
            int attackBonus = 0;
            int damageBonus = 0;
            // Iterate through all the equipped items, sum up different bonuses
            return new AttackStats()
            {
                Attack = attackBonus,
                DamageBonus = damageBonus
            };
        }
        
        public DefenseStats GetDefenseStats()
        {
            int defenseBonus = 0;
            int damageReduction = 0;
            // Iterate through all the equipped items, sum up different bonuses
            return new DefenseStats()
            {
                Defense = defenseBonus,
                DamageReduction = damageReduction
            };
        }
        
        /// <summary>
        /// Unequip an equipment piece. Return the item previously equipped if it was equipped
        /// </summary>
        /// <param name="slot"></param>
        /// <returns></returns>
        [CanBeNull]
        public Item Unequip(EquipmentSlot slot)
        {
            Item? item = equippedSlots[slot];
            if (item is IWeapon weapon)
            {
                if (weapon.IsTwoHanded)
                {
                    equippedSlots[EquipmentSlot.MainHand] = null;
                    equippedSlots[EquipmentSlot.OffHand] = null;
                }

                return item;
            }
            
            if(item != null) equippedSlots[slot] = null;
            return item;
        }
    }

    public enum EquipmentSlot
    {
        MainHand,
        OffHand,
        Chest,
        Legs,
        Head
    }
}
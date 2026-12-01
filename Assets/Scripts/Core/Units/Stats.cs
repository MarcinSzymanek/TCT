using UnityEngine;

public class Stats : MonoBehaviour
{
    private int Hp;
    private int Ap;

    private int MeleeAttack;
    private int MeleeDamageBonus;
    private int MeleeDefense;

    private int RangedAttack;
    private int RangedDamageBonus;
    private int RangedDefense;

    private int Armor;
    private int DamageReduction;
    
    public AttackStats GetMeleeAttack()
    {
        return new AttackStats
        {
            Attack = MeleeAttack,
            DamageBonus = MeleeDamageBonus,
        };
    }

    public AttackStats GetRangedAttack()
    {
        return new AttackStats
        {
            Attack = RangedAttack,
            DamageBonus = RangedDamageBonus,
        };
    }

    public DefenseStats GetMeleeDefense()
    {
        return new DefenseStats()
        {
            Defense = MeleeDefense,
            Armor = Armor,
            DamageReduction = DamageReduction,
        };
    }
    
    public DefenseStats GetRangedDefense()
    {
        return new DefenseStats()
        {
            Defense = RangedDefense,
            Armor = Armor,
            DamageReduction = DamageReduction,
        };
    }
}

public struct AttackStats
{
    public int Attack;
    public int DamageBonus;
}

public struct DefenseStats
{
    public int Defense;
    public int Armor;
    public int DamageReduction;
}

namespace GridEngine.UI.Abilities
{
    public interface IAttack
    {
        int MinDamage { get; }
        int MaxDamage { get; }
        int ToHitBonus { get; }
    }
}
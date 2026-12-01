namespace GridEngine.UI.Abilities
{
    public interface IAbility
    {
        int MinRange { get; }
        int MaxRange { get; }
        TargettingMode TargettingMode { get; }
        TargettingRules TargettingRules { get; }
        EgibleTargets EgibleTargets { get; }
    }
    
}
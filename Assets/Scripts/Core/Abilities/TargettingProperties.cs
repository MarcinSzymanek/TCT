namespace GridEngine.UI.Abilities
{
    /// <summary>
    /// Different shapes and ways to target
    /// </summary>
    public enum TargettingMode
    {
        /// <summary>
        /// Represents targeting in all directions within range, but only a single target
        /// </summary>
        SingleTarget,
        /// <summary>
        /// Can only target the actor
        /// </summary>
        Self,
        /// <summary>
        /// Target single unit in a line
        /// </summary>
        LineTarget,
        /// <summary>
        /// Target all units in a line
        /// </summary>
        LinePiercing,
        /// <summary>
        /// Target a point - an expanding square (grid) will target all applicable units, fx 3x3, 5x5, 7x7 etc
        /// </summary>
        PointSquare,
        /// <summary>
        /// Target a point - an expanding circle will target all applicable units
        /// </summary>
        CircleAtPoint,
    }

    /// <summary>
    /// Who can this ability affect
    /// </summary>
    public enum EgibleTargets
    {
        Allies = 1 << 0,
        Enemies = 1 << 1,
        Props = 1 << 2,
    }

    /// <summary>
    /// Additional targeting rules and tags
    /// </summary>
    public enum TargettingRules
    {
        TargetUnit,
        TargetGround,
        TargetSelf
    }
}
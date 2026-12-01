using GridEngine.UI.Abilities;
using UnityEngine;

namespace Core.Abilities
{
    public abstract class Ability
    {
        public abstract string Name { get; }
        public abstract string Description { get; }
        public abstract int MinRange { get; }
        public abstract int MaxRange { get; }
        public abstract TargettingMode TargettingMode { get; }
        public abstract TargettingRules TargettingRules { get; }
        public abstract EgibleTargets EgibleTargets { get; }
        public Sprite Sprite;
    }
}
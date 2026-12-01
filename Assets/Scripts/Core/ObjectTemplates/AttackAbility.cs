using UnityEngine;

[CreateAssetMenu(fileName = "AttackAbility", menuName = "Scriptable Objects/AttackAbility")]
public abstract class AttackAbility : ScriptableObject
{
    public string Name;
    public string Description;
}

using Core.Abilities;
using JetBrains.Annotations;
using UnityEngine;

namespace GridEngine.Core
{
    /// <summary>
    /// This component controls the targetting of weapons and abilities. It figures out whether the enemies are in range
    /// and draws appropriate UI elements (highlighting tiles fx)
    /// </summary>
    public class PlayerTargeting : USingleton<PlayerTargeting>
    {
        [SerializeField]
        private new bool enabled = false;

        private Unit targetingUnit;
        public Pos2? targetedPosition;

        protected override void OnEnable()
        {
            CursorTileChecker.Instance.Subscribe(OnTileMarked);
        }
        protected override void OnDisable()
        {
            if (CursorTileChecker.Instance == null) return;
            CursorTileChecker.Instance.Unsubscribe(OnTileMarked);
        }

        public void Activate(Unit unit)
        {
            enabled = true;
            targetingUnit = unit;
        }

        public void Deactivate()
        {
            Cleanup();
            enabled = false;
        }

        public void StartTargeting(Ability ability)
        {
            
        }

        private void Cleanup()
        {
            // Clear highlighted objects/tiles
        }

        public void Select()
        {
            // If a valid target is under the cursor, trigger the ability
        }

        private void OnTileMarked(Pos2 pos, [CanBeNull] Node2 node)
        {
            targetedPosition = pos;
        }
        
    }
    
    
}
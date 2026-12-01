using System.Collections.Generic;
using GridEngine.Core.Pathfinding;
using UnityEngine;

namespace GridEngine.Core
{
    using Path = System.Collections.Generic.Queue<AStarNode>;
    public class MoveAction : IAction
    {
        private readonly Path path;
        private readonly IAnimation animation;
        
        public Unit Actor { get; }

        public MoveAction(Path path, Unit unit, IAnimation animation)
        {
            this.path = path;
            this.Actor = unit;
            this.animation = animation;
        }

        /// <summary>
        /// TODO: Process on-move effects and tile events
        /// </summary>
        public void Execute()
        {
            AStarNode lastNode = null;
            foreach (var node in path)
            {
                // Check if the tile is damaging
                // Process on move effects, tile events
                // Reduce ap of the unit
                lastNode = node;
                Actor.UpdateAp(-GridMap.Instance[node.pos.x, node.pos.y].apCost);
                Actor.UpdatePosition(lastNode.pos);
                UnitMap.Instance.UpdatePosition(Actor);
            }
            // unit.GetMovement().Execute(path.ToVector3());
        }
    }
}
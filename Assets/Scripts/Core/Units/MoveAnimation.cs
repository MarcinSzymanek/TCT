using System.Collections.Generic;
using GridEngine.Core.Pathfinding;
using UnityEngine;

namespace GridEngine.Core
{
    public class MoveAnimation : IAnimation
    {
        private Movement movescript;
        private Queue<AStarNode> path;
        private AnimationQueue animationQueue;
        private int id;
        
        public MoveAnimation(Unit unit, Queue<AStarNode> path)
        {
            this.path = path;
            Debug.Log($"Animate movement: {unit.name}");
            movescript = unit.GetMovement();
        }

        public void Play(AnimationQueue animationQueue, int id)
        {
            this.animationQueue = animationQueue;
            this.id = id;
            movescript.Execute(path, this);
        }

        public void OnFinish()
        {
            animationQueue.SignalFinished(id);
        }
    }
}
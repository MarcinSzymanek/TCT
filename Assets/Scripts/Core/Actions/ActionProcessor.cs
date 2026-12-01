using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GridEngine.Core
{
    /// <summary>
    /// Processes and controls unit actions. Player actions will come via UI, AI actions will come via an AI brain.
    /// Should trigger automatic unit responses. Action queue should hold the actions, and can act as animation queue as well
    /// This will facilitate action -> reaction system  
    /// </summary>
    public class ActionProcessor : USingleton<ActionProcessor>
    {
        public event System.Action ActionFinished;
        public event System.Action<Unit> ActionStarted; 
        private Queue<IAction> actionQueue;
        [SerializeField]
        private AnimationQueue animationQueue;

        private bool processing = false;
        private bool animationPlaying = false;
        
        protected override void Awake()
        {
            base.Awake();
            actionQueue = new Queue<IAction>();
            animationQueue.OnAnimationFinished += AnimationFinishedCallback;
        }

        void Update()
        {
            // Process actions
            if (!processing) return;
            if (actionQueue.Count > 0)
            {
                var action = actionQueue.Dequeue();
                action.Execute();
                ActionStarted?.Invoke(action.Actor);
            }
            animationQueue.Play();
            animationPlaying = true;
            processing = false;
        }

        public void AnimationFinishedCallback()
        {
            ActionFinished?.Invoke();
            animationPlaying = false;
        }

        public void AddAction(IAction action)
        {
            actionQueue.Enqueue(action);
        }
        
        public void AddAction(IAction action, IAnimation anim)
        {
            if (animationPlaying || processing) return;
            actionQueue.Enqueue(action);
            animationQueue.AddAnimation(anim);
        }

        public void Play()
        {
            if (processing) return;
            processing = true;
        }
    }
}
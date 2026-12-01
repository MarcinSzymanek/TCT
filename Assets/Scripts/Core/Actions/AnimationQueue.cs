using System.Collections.Generic;
using UnityEngine;

namespace GridEngine.Core
{
    public class AnimationQueue : USingleton<AnimationQueue>
    {
        public event System.Action OnAnimationFinished;
        
        private Queue<IAnimation> pendingQueue;
        private Dictionary<int, IAnimation> playingSet;
        private int idCounter = 0;

        private bool playing = false;
        private bool inProgress = false;
        
        public void Play()
        {
            if (playing)
            {
                Debug.LogError("Animation Queue already playing");
                return;
            }
            playing = true;
            PlayNext();
        }

        void PlayNext()
        {
            IAnimation animation = pendingQueue.Dequeue();
            animation.Play(this, idCounter);
            playingSet.Add(idCounter, animation);
            idCounter++;
            inProgress = true;
        }

        void Awake()
        {
            pendingQueue = new Queue<IAnimation>();
            playingSet = new Dictionary<int, IAnimation>();
        }

        public void SignalFinished(int animId)
        {
            playingSet.Remove(animId);
            if (pendingQueue.Count == 0)
            {
                inProgress = false;
                playing = false;
                OnAnimationFinished?.Invoke();
                return;
            }
            PlayNext();
        }

        public void AddAnimation(IAnimation anim)
        {
            pendingQueue.Enqueue(anim);
        }
    }
}
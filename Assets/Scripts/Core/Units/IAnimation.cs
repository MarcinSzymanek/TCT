using UnityEngine;

namespace GridEngine.Core
{
    public interface IAnimation
    {
        public void Play(AnimationQueue animationQueue, int id);
        public void OnFinish();
    }
}
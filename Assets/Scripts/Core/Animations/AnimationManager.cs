using UnityEngine;
using System.Collections.Generic;

namespace GridEngine.Core {
	
	public class AnimationManager : USingleton<AnimationManager>
	{
		// Placeholder for Queue of animation lists to play
		Queue<List<int>> PendingQueue;
		// Start is called once before the first execution of Update after the MonoBehaviour is created
		void Awake()
		{
			PendingQueue = new();
		}

		// Update is called once per frame
		void Update()
		{
        
		}
	}
}

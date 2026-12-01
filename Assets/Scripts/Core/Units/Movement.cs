using System.Collections.Generic;
using UnityEngine;

namespace GridEngine.Core {
	using Pathfinding;
	using PosQueue = System.Collections.Generic.Queue<Vector3>;
	/// <summary>
	/// Controls movement visuals: moving along a path of positions 
	/// </summary>
	public class Movement : MonoBehaviour, FMD.IInternalProvider
	{
		[FMD.IntProvide]
		Movement script {get => this;}

		private Transform tf;
		private bool isSuspended = false;

		public float Speed = Constants.DEFAULT_ANIMATION_SPEED;
		
		void Awake()
		{
			tf = transform.root;
		}

		public void Execute(Queue<AStarNode> path, IAnimation animScript) {
			// Execute movement animation
			StartCoroutine(MoveRoutine(path, animScript));
		}
	
		System.Collections.IEnumerator MoveRoutine(Queue<AStarNode> path, IAnimation animScript) {
			while(path.Count > 0) {
				Pos2 pos = path.Dequeue().pos;
				Vector3 newPosition = new Vector3(pos.x, pos.y, 0f);
				
				while (Vector3.Distance(tf.position, newPosition) > 0.01f){
					if(isSuspended) yield return new WaitForFixedUpdate();
					tf.position = Vector3.MoveTowards(tf.position, newPosition, Speed * Time.fixedDeltaTime);
					yield return new WaitForFixedUpdate();
				}
			}
			animScript.OnFinish();
		}
		
		public void Suspend() {
			isSuspended = true;
		}
		public void Resume() {
			isSuspended = false;
		}

	}
}

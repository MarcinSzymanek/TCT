using UnityEngine;
using GridEngine.Core;

namespace GridEngine.DebugTools{
	/// <summary>
	/// Lookup tile and units under cursor
	/// Shows those in inspector
	/// </summary>
	public class LookupTool : MonoBehaviour
	{
		[SerializeField]
		private Pos2 pos;
		[SerializeField]
		private Node2 node;
		
		void Start()
		{
			CursorTileChecker.Instance.Subscribe(OnTileChanged);
		}

		private void OnTileChanged(Pos2 pos_, Node2 node_) {
			pos = pos_;
			node = node_;
		}
		
	}
}

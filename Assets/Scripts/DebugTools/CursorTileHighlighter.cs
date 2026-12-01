using UnityEngine;

namespace GridEngine.Core {
	using UnityEngine.Tilemaps;
	[RequireComponent(typeof(Tilemap))]
	public class CursorTileHighlighter : MonoBehaviour
	{
		public Tile highlightTile;
		private Tilemap map;
		public Tilemap floormap;
		
		[SerializeField]
		private Pos2 position;
		
		void Awake(){
			map = GetComponent<Tilemap>();
		}
		
		void Start()
		{
			CursorTileChecker.Instance.Subscribe(UpdateNode);
		}
		
		private void UpdateNode(Pos2 newPos, Node2 _){
			map.SetTile(new Vector3Int(position.x, position.y, 0), null);
			if (floormap.GetTile(new Vector3Int(newPos.x, newPos.y, 0)) == null) return;
			position = newPos;
			map.SetTile(new Vector3Int(position.x, position.y, 0), highlightTile);		
		}

	}
}


using UnityEngine;
using UnityEngine.Tilemaps;
			
namespace GridEngine.Core {
	[RequireComponent(typeof(Tilemap))]
	public class TileImporter : MonoBehaviour
	{
		public bool FloorMap = false;
		private Tilemap map;
		
		public void Awake() {
			map = GetComponent<Tilemap>();
		}
		
		public void Start(){
			GridMap.Instance.RegisterTilemap(map, FloorMap);
			Destroy(this);
		}
	}
}
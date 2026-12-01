using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

namespace GridEngine.Core {
	public class GridMap : USingleton<GridMap>
	{
		[System.Serializable]
		public class Map : Utils.SerialDict<Pos2, Node2> {}
		
		public Node2 this[int x, int y] => map[new Pos2(x, y)];
		public Node2 this[in Pos2 pos] => map[pos];
	
		[SerializeField]
		private Map map;
		
		public Map GetMap() => map;
	
		public bool CellBlocked(int x, int y) {
			return map[new Pos2(x, y)].fullyBlocked;
		}
	
		public bool CellBlocked(in Pos2 pos) {
			return map[pos].fullyBlocked;
		}
		
		public Node2? TryGetNode(int x, int y) {
			Pos2 pos = new Pos2(x, y);
			if(map.ContainsKey(pos)) return map[pos];
			return null;
		}
	
		public Node2? TryGetNode(in Pos2 pos) {
			if(map.ContainsKey(pos)) return map[pos];
			return null;
		}
		
		public bool Occupied(in Pos2 pos) {
			return map.ContainsKey(pos);
		}
	
		public void RegisterTilemap(Tilemap tilemap, bool isFloor = false) {
			if(map == null) {
				map = new Map();
			}
		
			BoundsInt bounds = tilemap.cellBounds;
			int floorCount = 0;
			int wallCount = 0;
			for (int x = bounds.xMin; x < bounds.xMax; x++) {
				for(int y = bounds.yMin; y < bounds.yMax; y++) {
					var tile = tilemap.GetTile(new Vector3Int(x, y, 0));
					if(tile == null) continue;
					
					if(isFloor) {
						RegisterFloor(x, y);
						floorCount++;
						continue;
					}
					
					if(tile is Tiles.TileLogic logicTile){
						Register(x, y, logicTile.Data);
						wallCount++;
					}
				}
			}
			//Debug.Log($"Added {floorCount} floors, {wallCount} walls");
		}
		
		public void SetBlocked(int x, int y, bool blocked){
			Pos2 pos = new Pos2(x, y);
			if(Occupied(pos)) map[pos].fullyBlocked = blocked;
		}
	
		public void Register(int x, int y, Tiles.TileData data) {
			Pos2 pos = new Pos2(x, y);
			map[pos] = new Node2(data);
		}
	
		public void RegisterFloor(int x, int y) {
			Pos2 pos = new Pos2(x, y);
			if(Occupied(pos)){
				return;
			}
			map[pos] = Node2Extensions.MakeEmpty();
		}
	}

	public class ExceptionInsertNodeBlocked : System.Exception {
		private readonly Pos2 pos;
		public override string Message
		{
			get { return $"Tried to insert into an occupied cell at: {pos}"; }
		}
		public ExceptionInsertNodeBlocked(in Pos2 data) {
			pos = data;
		}
	}
}

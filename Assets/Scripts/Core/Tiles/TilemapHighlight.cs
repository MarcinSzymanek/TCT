using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

namespace GridEngine.Tiles {
	using Core;
	public class TilemapHighlight: MonoBehaviour
	{
		public Color HighlightColor;
		
		[SerializeField]
		private Tile highlightTile;
		
		private MaterialPropertyBlock propBlock;
	
		private HashSet<Pos2> highlightedTiles;
		private Tilemap tilemap;
	
		void Awake()
		{
			highlightedTiles = new	HashSet<Pos2>();
			tilemap = GetComponent<Tilemap>();
			propBlock = new MaterialPropertyBlock();
			propBlock.SetColor("_Color", HighlightColor);
			GetComponent<TilemapRenderer>().SetPropertyBlock(propBlock);
		}
	
		public void SetHighlightedTiles(HashSet<Pos2> newHighlights) {
			ClearHighlighted();
			
			foreach(var pos in newHighlights) {
				tilemap.SetTile(new Vector3Int(pos.x, pos.y), highlightTile);
			}
			
			highlightedTiles = newHighlights;
		}
		
		public void ClearHighlighted() {
			foreach(var pos in highlightedTiles) {
				tilemap.SetTile(new Vector3Int(pos.x, pos.y), null);	
			}
		}
	}
}

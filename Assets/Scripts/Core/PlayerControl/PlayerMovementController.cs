using System.Collections.Generic;
using GridEngine.Core;
using GridEngine.Tiles;
using UnityEngine;

namespace Core.PlayerControl
{
    public class PlayerMovementController : USingleton<PlayerMovementController>
    {
		private new bool enabled = true;
		
        [SerializeField]
		private Unit selected;
		[SerializeField]
		private TilemapHighlight movementTileHighlight;

		private Pos2? reachablePosition;

		private HashSet<Pos2> reachableTiles;

		protected override void Awake(){
			base.Awake();
			reachableTiles = new HashSet<Pos2>();
		}
		
		protected override void OnEnable() {
			base.OnEnable();
			CursorTileChecker.Instance.Subscribe(OnTileHighlighted);
		}

		protected override void OnDisable()
		{
			if (CursorTileChecker.Instance != null)
				CursorTileChecker.Instance.Unsubscribe(OnTileHighlighted);
			base.OnDisable();
		}
		
		private void OnTileHighlighted(Pos2 tile, Node2 _)
		{
			if(!enabled) return;
			if(!reachableTiles.Contains(tile)) {
				reachablePosition = null;
				MoveMarker.Instance.ClearMarkedTiles();
				return;
			}
			// Call astar to check shortest path
			// Draw path (UI)
			
			// Indicate how much AP it costs somehow
			reachablePosition = tile;
			var path = MovementSystem.Instance.GetShortestPath(selected, reachablePosition.Value);
			Queue<Pos2> positions = new Queue<Pos2>();
			foreach (var pos in path)
			{
				positions.Enqueue(new Pos2(pos.pos));
			}
			MoveMarker.Instance.SetMarkedTiles(positions);
		}
		
		/// <summary>
		/// If a valid tile is highlighted, trigger movement
		/// </summary>
		public void Select() {
			if(!enabled) return;
			if(reachablePosition != null && reachablePosition != selected.GetPosition()) {
				Debug.Log($"Player wants to move unit {selected} to tile {reachablePosition}");
				var path = MovementSystem.Instance.GetShortestPath(selected, reachablePosition.Value);

				Cleanup();
				PlayerActionController.Instance.TriggerMovement(path);
				enabled = false;
			}
		}

		/// <summary>
		/// Activate the movement mode
		/// Highlight possible tiles 
		/// </summary>
		public void Activate(Unit unit)
		{
			selected = unit;
			reachableTiles = MovementSystem.Instance.CheckAvailableMoves(unit);
			movementTileHighlight.SetHighlightedTiles(reachableTiles);
			enabled = true;
		}

		public void Deactivate()
		{
			Cleanup();
			enabled = false;
		}
		
		private void Cleanup()
		{
			movementTileHighlight.ClearHighlighted();
			MoveMarker.Instance.ClearMarkedTiles();
			selected = null;
			reachablePosition = null;
			reachableTiles.Clear();
		}
		
    }
}
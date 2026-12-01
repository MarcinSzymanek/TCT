using UnityEngine;

namespace GridEngine.Core {
	using Pathfinding;
	using System.Collections.Generic;
	
	public class MovementSystem : USingleton<MovementSystem>
	{
		private Grid grid;
		
		protected override void Awake() {
			base.Awake();
			if(grid == null) grid = Object.FindFirstObjectByType<Grid>();
		}
		
		public HashSet<Pos2> CheckAvailableMoves(Unit unit) {
			return AStar.CalculateMoves(unit.GetPosition(), unit.Ap, GridMap.Instance.GetMap());
		}
		
		public Queue<AStarNode> GetShortestPath(Unit unit, Pos2 targetPosition) {
			var result = AStarShortestPath.CalculateShortestPath(unit.GetPosition(), targetPosition, GridMap.Instance.GetMap(), unit.Ap);
			// Debug.Log("Shortest path size: " + result.Count);
			// result.LogPath();
			return result.ToQueue();
		}
		
		public Pos2 ToCellPosition(Vector3 position){
			Vector3Int cellPos = grid.WorldToCell(position);
			return new Pos2(cellPos.x, cellPos.y);
		}

		public void TriggerMovement(Unit unit, HashSet<AStarNode> path) 
		{
			foreach (AStarNode n in path)
			{
				// unit.GetMovement().QueueMovement();
			}
		}
	}
}

using UnityEngine;
using System.Collections.Generic;

namespace GridEngine.Core.Pathfinding {
	using Map = IDictionary<Pos2, Node2>;
	using Path = HashSet<ReachableNode>;
using System;
	
	public class AStar
	{
		/// <summary>
		/// Check whether unit can move in cardinal directions from one tile to its neighbour
		/// Only use this to check for neighbours (we skip distance validation here)
		/// </summary>
		/// <param name="from">Node to move from</param>
		/// <param name="to">Node to move to</param>
		/// <param name="map">Map of Pos2 to Node2</param>
		/// <returns>
		/// -1 : Unreachable node. 
		/// Positive Value: Ap Cost
		/// </returns>
		private static int CanMoveTo(in Pos2 from, in Pos2 to, Map map) {
			// Fully blocked check
			Node2 nt = map[to];
			Node2 nf = map[from];
			if (nt.fullyBlocked) return -1;

			// Determine movement direction
			Directions dir;
			if (to.x > from.x) dir = Directions.Right;
			else if (to.x < from.x) dir = Directions.Left;
			else if (to.y > from.y) dir = Directions.Up;
			else if (to.y < from.y) dir = Directions.Down;
			else return -1; // same node

			// Check if movement is blocked from 'from'
			if ((nf.blockedMoveDir & dir) != 0) return -1;
		
			Directions oppositeDir = Opposite(dir);
			if ((nt.blockedMoveDir & oppositeDir) != 0) return -1;

			return nt.apCost;
		}
		

		/// <summary>
		/// Calculate valid moves for a character
		/// TODO: Flying creatures should have the same cost for each node
		/// TODO: Maybe having ap cost with the positions is correct? We still need to calculate actual path though.
		/// </summary>
		/// <param name="initialPosition"></param>
		/// <param name="ap"></param>
		/// <param name="map"></param>
		/// <returns>Set of valid positions to move to</returns>
		public static HashSet<Pos2> CalculateMoves(Pos2 initialPosition, int ap, Map map) {
			Queue<ReachableNode> open = new Queue<ReachableNode>();
			open.Enqueue(new ReachableNode(initialPosition, ap));
			HashSet<Pos2> finished = new HashSet<Pos2>();
			
			AlgorithmData data = new AlgorithmData { open = open, finished = finished, map = map };
			
			while(data.open.Count > 0) {
				var node = data.open.Dequeue();
				
				CheckReachableNeighbours(node, data);
			}
			data.finished.Remove(initialPosition);
			return data.finished;
		}
		
		/// <summary>
		/// Check neighbour nodes. Add all nodes which can be reached 
		/// </summary>
		/// <param name="current"></param>
		/// <param name="algData"></param>
		private static void CheckReachableNeighbours(ReachableNode current, AlgorithmData algData) {
			foreach (var dir in Globals.AllDir) {
				Pos2 to = current.pos.AddDir(dir);
				if(algData.finished.Contains(to)) continue;
				if (UnitMap.Instance.CheckPosition(to) != null) continue;
				
				int cost = algData.map[to].apCost;
				if((current.apRemaining - cost) < 0) continue;
				// If the node is reachable and not in finished, add it to Open
				algData.open.Enqueue(new ReachableNode(to, current.apRemaining - cost));
			}
			
			algData.finished.Add(current.pos);
		}
		

		
		// Helper to get the opposite direction
		private static Directions Opposite(Directions dir) => dir switch
		{
			Directions.Up => Directions.Down,
			Directions.Down => Directions.Up,
			Directions.Left => Directions.Right,
			Directions.Right => Directions.Left,
			_ => Directions.None
		};
	
		private class AlgorithmData {
			public Queue<ReachableNode> open;
			public HashSet<Pos2> finished;
			public HashSet<ReachableNode> result;
			public Map map;
		}
		

	}
}

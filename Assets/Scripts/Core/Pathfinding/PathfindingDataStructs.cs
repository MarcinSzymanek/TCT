using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
namespace GridEngine.Core.Pathfinding {
	using AstarPath = HashSet<AStarNode>;
	
	public struct ReachableNode : IEquatable<ReachableNode>
	{
		public Pos2 pos;
		public readonly int apRemaining;
	
		public ReachableNode(in Pos2 coords, int cost) {
			pos.x = coords.x;
			pos.y = coords.y;
			apRemaining = cost;
		}


		public bool Equals(ReachableNode other)
		{
			return pos.Equals(other.pos) && apRemaining == other.apRemaining;
		}

		public override bool Equals(object obj)
		{
			return obj is ReachableNode other && Equals(other);
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(pos, apRemaining);
		}
	}
	
	public class AStarNode : IEquatable<AStarNode>
	{
		public Pos2 pos;
		public AStarNode previous;
		public readonly int costSoFar;
	
		public AStarNode(in Pos2 coords, int cost) {
			pos.x = coords.x;
			pos.y = coords.y;
			costSoFar = cost;
		}

		public bool Equals(AStarNode other)
		{
			return pos.Equals(other.pos) && costSoFar == other.costSoFar;
		}

		public override bool Equals(object obj)
		{
			return obj is AStarNode other && Equals(other);
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(pos, costSoFar);
		}
	}
	
	public static class MapCache
	{
		public static Node2[] BuildNodeArray(
			IDictionary<Pos2, Node2> map,
			out Dictionary<Pos2, int> indexMap,
			out Pos2[] reverseIndex)
		{
			int count = map.Count;

			Node2[] nodes = new Node2[count];
			indexMap = new Dictionary<Pos2, int>(count);
			reverseIndex = new Pos2[count];

			int i = 0;
			foreach (var kvp in map)
			{
				nodes[i] = kvp.Value;
				indexMap[kvp.Key] = i;
				reverseIndex[i] = kvp.Key;
				i++;
			}

			return nodes;
		}
	}

	public struct DecisionNode {
		public int x, y;
		public int apCost;
		public int desirability;
	}

	public static class PathExtensions
	{
		public static void LogPath(this AstarPath path)
		{
			StringBuilder sb = new StringBuilder("Path results: \n");
			int length = path.Count;
			int i = 0;
			foreach (var node in path)
			{
				sb.Append(node.pos.ToString());
				if(i < length - 1) sb.Append(" -> ");
				i++;
			}
			
			UnityEngine.Debug.Log(sb.ToString());
		}

		public static Queue<AStarNode> ToQueue(this AstarPath path)
		{
			Queue<AStarNode> queue = new Queue<AStarNode>();
			foreach (var node in path)
			{
				queue.Enqueue(node);
			}

			return queue;
		}

		public static Queue<Pos2> ToPosQueue(this AstarPath path)
		{
			Queue<Pos2> queue = new Queue<Pos2>();
			foreach (var node in path)
			{
				queue.Enqueue(new Pos2(node.pos));
			}

			return queue;
		}
	}
	
}

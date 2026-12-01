using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GridEngine.Core {
	[Serializable]
	public struct Pos2 {
		public int x, y;

		public Pos2(int x_, int y_) {
			x = x_;
			y = y_;
		}
		
		public Pos2(in Pos2 pos) {
			x = pos.x;
			y = pos.y;
		}
	
		public Pos2 Up()    => new Pos2(x, y - 1);
		public Pos2 Down()  => new Pos2(x, y + 1);
		public Pos2 Left()  => new Pos2(x - 1, y);
		public Pos2 Right() => new Pos2(x + 1, y);
		
		public override bool Equals(object obj)
		{
			return obj is Pos2 other && x == other.x && y == other.y;
		}
		
		public static bool operator ==(Pos2 left, Pos2 right) {
			return left.x == right.x && left.y == right.y;
		}
		
		public static bool operator !=(Pos2 left, Pos2 right) {
			return !(left == right);
		}

		public override int GetHashCode()
		{
			unchecked
			{
				return (x * 397) ^ y;
			}
		}
	
		public override string ToString() => $"({x}, {y})";
	}


	// Represents a node on a map.
	[Serializable]
	public class Node2
	{
		public bool fullyBlocked;
		public bool blockFlying;
		public Directions blockedMoveDir;
		public Directions blockedProjectileDir;
		public int apCost;

		public Node2(Tiles.TileData data) {
			fullyBlocked = data.fullyBlocked;
			blockFlying = data.blockFlying;
			blockedMoveDir = data.blockedMoveDir;
			blockedProjectileDir = data.blockedProjectileDir;
			apCost = data.apCost;
		}

		public Node2(bool fullBlock, bool flyBlock, Directions blockMove, Directions blockProj, int additionalCost = 0) {
			blockedMoveDir = blockMove;
			blockedProjectileDir = blockProj;
			blockFlying = flyBlock;
			fullyBlocked = fullBlock;
			apCost = GridConfig.BaseApCost + additionalCost;
		}
	}


	public static class Node2Extensions {
		public static Directions BlockAll() => (Directions) 15;
	
		public static Node2 MakeEmpty(Directions bDir = Directions.None) {
			return new Node2(false, false, bDir, Directions.None);
		}
	
		public static Node2 MakeBlocking() {
			return new Node2(true, true, BlockAll(), BlockAll());
		}
	
	
		public static int ManDistance(this in Pos2 from, in Pos2 to) {
			return (Mathf.Abs(to.x - from.x) + Mathf.Abs(to.y - from.y));
		}
	
		public static float EucDistance(this in Pos2 from, in Pos2 to) {
			return Mathf.Sqrt(Mathf.Pow(to.x - from.x, 2) + Mathf.Pow(to.y - from.y, 2));
		}
	
		public static float DiagDistance(this in Pos2 from, in Pos2 to) {
			return Mathf.Max(Mathf.Abs(to.x - from.x), Mathf.Abs(to.y - from.y));
		}
		
		// Pos2 extensions to, but maybe we don't need a separate class
		public static Pos2 AddDir(this Pos2 pos, Directions dir) => dir switch {
			Directions.Up => pos.Up(),	
			Directions.Down => pos.Down(),	
			Directions.Left => pos.Left(),	
			Directions.Right => pos.Right(),
			_ => throw new ArgumentException("Invalid value in AddDir")
		};

		public static Queue<Vector3> ToVector3(this Queue<Pos2> queue)
		{
			var pos = queue.Select(x => new Vector3(x.x, x.y, 0));
			return new Queue<Vector3>(pos);
		}
		
	}

}

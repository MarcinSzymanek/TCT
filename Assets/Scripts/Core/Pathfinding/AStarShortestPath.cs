using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GridEngine.Core;
using UnityEngine;

namespace GridEngine.Core.Pathfinding
{
	using Path = HashSet<AStarNode>;
	using Map = IDictionary<Pos2, Node2>;
	
    public class AStarShortestPath
    {
        /// <summary>
        /// Calculate a single shortest path to the target position
        /// This should be called after CalculateMoves has already confirmed the moves are valid
        /// </summary>
        /// <param name="initialPosition"></param>
        /// <param name="targetPosition"></param>
        /// <returns></returns>
        public static Path CalculateShortestPath(Pos2 initialPosition, Pos2 targetPosition, GridMap.Map map, int ap) {
	        Node2[] nodes = MapCache.BuildNodeArray(map, out var indexMap, out var reverseIndex);
        	PriorityQueue<AStarNode> open = new PriorityQueue<AStarNode>();
        	open.Enqueue(new AStarNode(initialPosition, ap), int.MaxValue);
        	Path shortestPath = new Path();
	        HashSet<Pos2> visited = new HashSet<Pos2>();
			
        	ShortestPathData data = new ShortestPathData {open = open, result = shortestPath, map = map, visited = visited, target = targetPosition};
        	bool success = false;
			
        	while(data.open.Count > 0) {
        		var node = data.open.Dequeue();
        		if(node.pos == targetPosition) {
        			success = true;
			        data.result = CalculateResult(node);
        			break;
        		}
        		CheckShortestNeighbours(node, data);
        	}

	        if (success) return data.result; 

	        Debug.LogError($"Could not calculate shortest path from: {initialPosition} to: {targetPosition}");
        	throw new InvalidOperationException();
        }

        private static Path CalculateResult(AStarNode target)
        {
	        Path path = new Path();
	        AStarNode current = target;
	        while (current.previous != null)
	        {
		        path.Add(current);
	            current = current.previous;
	        }

	        return path.Reverse().ToHashSet();
        }
		
        private static void CheckShortestNeighbours(AStarNode current, ShortestPathData algData) {
            foreach (var dir in Globals.AllDir) {
                Pos2 to = current.pos.AddDir(dir);
                if(algData.visited.Contains(to)) continue;
                if(!algData.map.ContainsKey(to)) continue;
                // Skip nodes blocked by units
                if(UnitMap.Instance.CheckPosition(to) != null) continue;
                
                int newCost = current.costSoFar + algData.map[to].apCost;
				
                // If the node is reachable and not in finished, add it to Open
                int priority = current.costSoFar + to.ManDistance(algData.target);
                AStarNode nextNode = new AStarNode(to, newCost);
                nextNode.previous = current; 
                algData.open.Enqueue(nextNode, priority);
            }
			
            algData.visited.Add(current.pos);
        }
		
        private class ShortestPathData {
	        public PriorityQueue<AStarNode> open;
	        public HashSet<Pos2> visited;
	        public Path result;
	        public Pos2 target;
	        public Map map;
        }
    }
}
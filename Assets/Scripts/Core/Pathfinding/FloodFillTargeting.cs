using System.Collections.Generic;
using GridEngine.Core;
using GridEngine.UI.Abilities;

namespace Core.Pathfinding
{
    using Map = Dictionary<Pos2, Node2>;
    /// <summary>
    /// Uses floodfill to scan for targets as well as tiles the ability can target
    /// </summary>
    public static class FloodFillTargeting
    {
        public static TilesAndUnitsResult GetTilesAndTargetsInRange(TargetingParameters targetingParameters)
        {
            HashSet<Pos2> tilesResult = new HashSet<Pos2>();
            HashSet<Unit> targetsResult = new HashSet<Unit>();
            HashSet<Pos2> finished = new HashSet<Pos2>();
            Queue<Pos2> open = new Queue<Pos2>();
            open.Enqueue(targetingParameters.start);
            Map map = targetingParameters.nodeMap;
            
            AlgorithmData data = new AlgorithmData()
            {
                startPos =  targetingParameters.start,
                open = open,
                finished = finished,
                minRange = targetingParameters.minRange,
                maxRange = targetingParameters.maxRange,
                validTargets =  targetingParameters.validTargets,
                ownerFaction = targetingParameters.selfFaction,
                tilesResult = tilesResult,
                unitsResult = targetsResult,
                map = map
            };
            while (open.Count > 0)
            {
                Pos2 pos = open.Dequeue();
                CheckNeighbours(pos, data);
                data.finished.Add(pos);
            }

            return new TilesAndUnitsResult()
            {
                tilesResult = data.tilesResult,
                unitsResult = data.unitsResult,
            };
        }

        private static void CheckNeighbours(Pos2 pos, AlgorithmData algData)
        {
            foreach (var dir in Globals.AllDir) {
                Pos2 to = pos.AddDir(dir);
                if(algData.finished.Contains(to)) continue;
                if (to.ManDistance(algData.startPos) > algData.maxRange) continue;
                algData.open.Enqueue(to);
                if (to.ManDistance(algData.startPos) < algData.minRange) continue;
                
                // Check if the tile has a unit on it
                var unit = UnitMap.Instance.CheckPosition(to);
                bool isEgibleTarget = false;
                if (unit != null)
                {
                    if (IsEgibleTarget(algData.ownerFaction, unit.Faction, algData.validTargets))
                    {
                        algData.unitsResult.Add(unit);
                        isEgibleTarget = true;
                    }
                }
                
                // Check if the tile is a wall, walls are not targetable by default
                if (algData.map[to].fullyBlocked)
                {
                    if (!isEgibleTarget) continue;
                }
				algData.tilesResult.Add(to);
            }
        }
        
        private class AlgorithmData {
            public Pos2 startPos;
            public int minRange;
            public int maxRange;
            public Queue<Pos2> open;
            public HashSet<Pos2> finished;
            public HashSet<Pos2> tilesResult;
            public HashSet<Unit> unitsResult;
            public Map map;
            public UnitFaction ownerFaction;
            public EgibleTargets validTargets;
        }

        private static bool IsEgibleTarget(UnitFaction ownerFaction, UnitFaction targetFaction, EgibleTargets validTargets)
        {
            switch (validTargets)
            {
                case(EgibleTargets.Allies):
                {
                    if (ownerFaction == targetFaction) return true;
                    break;
                }
                case (EgibleTargets.Enemies):
                {
                    if (ownerFaction != targetFaction) return true;
                    break;
                }
            }
            return false;
        }
    }
    
    public class TargetingParameters
    {
        public Pos2 start;
        public int minRange;
        public int maxRange;
        public EgibleTargets validTargets;
        public UnitFaction selfFaction;
        public Map nodeMap;
    }

    public class TilesAndUnitsResult
    {
        public HashSet<Pos2> tilesResult;
        public HashSet<Unit> unitsResult;
    }
}
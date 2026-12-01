using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace GridEngine.Core {
	using System;
	/// <summary>
	/// Storage class for conveniently grouping units for the turn controller
	/// If units can act in any order (belong to the same faction, and all act at the same time in turn order)
	/// they can be grouped and passed around in a segment like this one
	/// </summary>
	public class UnitSegment
	{
		private List<Unit> units;
		public readonly UnitFaction faction;
		public List<Unit> Units {get => units;}
		
		public int Count {get => units.Count;}
		public bool IsEmpty {get => units.Count == 0;}
		
		public UnitSegment(UnitFaction faction_, ICollection<Unit> units_) {
			if(units_.Count == 0) throw new ArgumentException($"{this.GetType()} ctor: Empty collection");
			faction = faction_;
			units = units_.ToList();
		}
		
		public virtual void AddUnit(Unit unit) {
			units.Add(unit);
		}
		
		public virtual void RemoveUnit(Unit unit) {
			units.Remove(unit);
		}
	}
	
	/// <summary>
	/// Storage class for holding units belonging to the same faction.
	/// The segment groups them by initative range
	/// For example units with initatives (1, 3, 5, 10) will mean this segment's
	/// Initiative ranges are 1 (min) - 10 (max)
	/// </summary>
	public class InitiativeSegment {
		private UnitSegment segment;
		private int maxInitiative = int.MinValue;
		private int minInitiative = int.MaxValue;
		
		/// <summary>
		/// Passthrough public properties
		/// </summary>
		public List<Unit> Units {get => segment.Units;}
		public bool IsEmpty {get => segment.IsEmpty;}
		public int Count {get => segment.Count;}
		public UnitFaction Faction {get => segment.faction;}
		public UnitSegment Segment {get => segment;}
		
		public int MaxInitiative {get => maxInitiative;}
		public int MinInitiative {get => minInitiative;}
		public (int, int) InitiativeRange {get => (MinInitiative, MaxInitiative);}
		
		/// <summary>
		/// ctor for InitiativeSegment.
		/// Caller might have to recompute order of segments after this
		/// </summary>
		/// <param name="faction_">Faction this segment belongs to</param>
		/// <param name="units_">Units to populate the segment with</param>
		public InitiativeSegment(UnitFaction faction_, ICollection<Unit> units_) {
			segment = new UnitSegment(faction_, units_);
			foreach(var u in units_) {
				if(u.Initiative < minInitiative) minInitiative = u.Initiative;
				if(u.Initiative > maxInitiative) maxInitiative = u.Initiative;
			}
		}
		
		/// <summary>
		/// Add a unit to the segment. Returns true if min/max initiative has been changed
		/// </summary>
		/// <returns>Whether the min/max values have changed</returns>
		public bool AddUnit(Unit unit) {
			Units.Add(unit);
			// No mutation occured. Reordering is not necessary
			if(unit.Initiative >= minInitiative && unit.Initiative <= maxInitiative) return false;
			
			if(unit.Initiative < minInitiative) minInitiative = unit.Initiative;
			if(unit.Initiative > maxInitiative) maxInitiative = unit.Initiative;
			
			return true;
		}
		
		/// <summary>
		/// Remove a unit from the segment. Returns true if min/max initiative has been changed
		/// </summary>
		/// <param name="unit"></param>
		/// <returns></returns>
		public bool RemoveUnit(Unit unit) {
			Units.Remove(unit);
			if(Count == 0) return true;
			// No mutation occured. Reordering is not necessary
			if(unit.Initiative > minInitiative && unit.Initiative < maxInitiative) return false;
			bool mutated = false;
			
			int minInitAfterChange = int.MaxValue;
			int maxInitAfterChange = int.MinValue;
			foreach(var u in Units) {
				minInitAfterChange = Math.Min(minInitAfterChange, u.Initiative);
				maxInitAfterChange = Math.Max(maxInitAfterChange, u.Initiative);
			}
			if(maxInitAfterChange != maxInitiative) {
				maxInitiative = maxInitAfterChange;
				mutated = true;
			}
			if(minInitAfterChange != minInitiative){
				minInitiative = minInitAfterChange;
				mutated = true;
			}
			return mutated;
		}
	}
	
	public static class InitiativeSegmentExtensions {
		// These extensions only make sense when used with 
	
		/// <summary>
		/// Split a segment around a new unit. The unit must have a different faction then the segment
		/// </summary>
		/// <param name="segment"></param>
		/// <param name="newUnit"></param>
		/// <returns>3 segments: units acting before, a segment with the new unit and units acting after</returns>
		public static List<InitiativeSegment> SplitSegment(InitiativeSegment segment, Unit newUnit) {
			if(newUnit.Faction == segment.Faction) throw new 
				InvalidOperationException("Invalid split segment operation. Unit belongs to segment faction. Use InitiativeSegment.Add(unit) instead");
			
			if(segment.Count < 2) throw new ArgumentException("Cannot split segment with 1 or less units");
			
			List<InitiativeSegment> result = new();		
			List<Unit> lower = new();
			List<Unit> higher = new();
			foreach (var u in segment.Units)
			{
				if (u.Initiative > newUnit.Initiative)
					higher.Add(u);
				else if(u.Initiative == newUnit.Initiative && newUnit.Faction == UnitFaction.Monsters) higher.Add(u);
				else
					lower.Add(u);
			}
		
			// We can only split a segment if the previous operation gave us two lists with units inside them
			if(higher.Count == 0 || lower.Count == 0) {
				throw new InvalidOperationException("Cannot split this segment: unit must fall between segment min and max initiative boundaries");
			}
		
			var actsBefore = new InitiativeSegment(segment.Faction, higher);
			var newSegment = new InitiativeSegment(newUnit.Faction, new List<Unit> {newUnit});
			var actsAfter = new InitiativeSegment(segment.Faction, lower);
		
			return result;
		}
	
		/// <summary>
		/// Merge the desired segments. After the operation, only the returned segment is valid
		/// </summary>
		/// <returns>Segment containing the contents of both input segments</returns>
		public static InitiativeSegment MergeSegments(InitiativeSegment left, InitiativeSegment right) {
			if (left == null || right == null) throw new ArgumentNullException("Merge segment called with null input");
		
			if(left.Count == 0 && right.Count == 0) throw new InvalidCastException("Cannot merge empty segments");
		
			if(left.Count == 0) return right;
			if(right.Count == 0) return left;
		
			InitiativeSegment to = left.Count > right.Count? left : right;
			InitiativeSegment from = to == left? right : left;
		
			to.Units.AddRange(from.Units);
		
			return to;
		}
	
	}
}

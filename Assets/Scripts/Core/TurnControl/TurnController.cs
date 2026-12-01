using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace GridEngine.Core {
	public class TurnController
	{
		private List<InitiativeSegment> buffer;
		private int currentIndex = 0;
		private int currentTurn;
		
		public int CurrentTurn {get => currentTurn;}
		
		public void Setup(ICollection<Unit> units) {
			buffer = new List<InitiativeSegment>(units.Count);
			foreach(var unit in units) {
				PlaceUnit(unit);	
			}
			Debug.Log("Initial unit placement: ");
			foreach(var segment in buffer) {
				foreach(var unit in segment.Units) {
					Debug.Log($"{unit.Name}");
				}
			}
			currentTurn = 1;
			Log.Debug($"Combat start. Turn 1");
		}
		
		public void Reset() {
			buffer.Clear();
			Log.Debug($"Combat end. Turn {currentTurn}");
			currentTurn = 0;
		}
		
		private bool ShouldAddToSameFaction(Unit unit, InitiativeSegment current, InitiativeSegment next) {
			// If unit initiative is less than min of this segment
			// Check the next segment. Otherwise add the unit to this segment
			if(unit.Initiative <= current.MinInitiative) {
				// If next MaxInit is the same as unit, only move on to the next segment if it's a non-player unit
				if(next.MaxInitiative > unit.Initiative) return false;
				if(next.MaxInitiative ==  unit.Initiative && unit.Faction != UnitFaction.Player) return false;
			}
						
			return true;
		}
		
		private bool ShouldSplit(Unit unit, InitiativeSegment segment) {
			if(segment.MinInitiative < unit.Initiative && segment.MaxInitiative > unit.Initiative) return true;
			if(segment.MinInitiative == unit.Initiative && unit.Faction == UnitFaction.Player) return true;
			return false;
		}
		
		private void Swap(int idxLeft, int idxRight) {
			var temp = buffer[idxLeft];
			buffer[idxLeft] = buffer[idxRight];
			buffer[idxRight] = temp;
		}
		
		private void PlaceUnit(Unit unit) {
			int? removeIndex = null;
			Debug.Log($"Placing unit: {unit.Name}");
			
			if(buffer.Count < 1) {
				buffer.Add(new InitiativeSegment(unit.Faction, new Unit[] {unit}));
				Debug.Log($"First unit placed: {unit.Name}");
				Debug.Log($"Count after place: {buffer.Count}");
				return;
			}
			
			for(int i = 0; i < buffer.Count; i++) {
				
				// If same faction, check whether we should add
				if(buffer[i].Faction == unit.Faction) {
					// Add if last element
					if(i == buffer.Count - 1) {
						buffer[i].AddUnit(unit);
						return;
					}
					// Compare unit, current and next segment initiatives
					if(ShouldAddToSameFaction(unit, buffer[i], buffer[i + 1])){
						buffer[i].AddUnit(unit);
						return;
					}
				}
				
				if(i == 0 && unit.Initiative > buffer[i].MaxInitiative) {
					buffer.Insert(0, new InitiativeSegment(unit.Faction, new List<Unit> {unit}));
					return;
				}
				
				// Buffer[i] is opposite faction.
				// Check if we should split
				if(ShouldSplit(unit, buffer[i])) {
					var splitSegments = InitiativeSegmentExtensions.SplitSegment(buffer[i], unit);
					for(int j = 0; j < 3; j++) {
						buffer.Insert(i + j + 1, splitSegments[j]);
					}
					removeIndex = i;
					Debug.Log($"Remove index: {removeIndex}");
					break;
				}
				
				if(i == buffer.Count - 1){
					buffer.Add(new InitiativeSegment(unit.Faction, new Unit[] {unit}));
					Debug.Log($"Count after place: {buffer.Count}");
					return;
				}
				
			}
			
			if(removeIndex != null) buffer.RemoveAt(removeIndex.Value);
		}
		
		public (UnitSegment, int) AdvanceTurn() {
			currentIndex++;
			if(currentIndex == buffer.Count) {
				currentIndex = 0;
				Log.Debug($"Turn {currentTurn} begins");
				currentTurn++;
			}
			return (buffer[currentIndex].Segment, currentTurn);
		}
		
		public UnitSegment GetCurrentTurnUnits() => buffer[currentIndex].Segment; 
		
	}
	
}

using UnityEngine;

namespace GridEngine.Core {
	public class UnitMap : USingleton<UnitMap>
	{
		[System.Serializable]
		public class PMap : Utils.SerialDict<Unit, Pos2> {}
		[System.Serializable]
		public class UMap : Utils.SerialDict<Pos2, Unit> {}
		
		[SerializeField]
		private PMap posMap;
		[SerializeField]
		private UMap unitMap;
		
		public void Register(Unit unit) {
			Pos2 pos = unit.GetPosition();
			unitMap[pos] = unit;
			posMap[unit] = pos;
		}
		
		public void Unregister(Unit unit) {
			if(posMap.ContainsKey(unit)) {
				posMap.Remove(unit);
				unitMap.Remove(unit.GetPosition());
			}
		}
		
		public void UpdatePosition(Unit unit) {
			Pos2 pos = unit.GetPosition();
			Pos2 oldPos = posMap[unit];
			if(posMap.ContainsKey(unit))
			{
				unitMap.Remove(oldPos);
				posMap[unit] = pos;
				unitMap[pos] = unit;	
			}
		}
		
		public Unit? CheckPosition(Pos2 pos) {
			return unitMap.TryGetValue(pos, out Unit unit)? unit : null;
		}
	}
}
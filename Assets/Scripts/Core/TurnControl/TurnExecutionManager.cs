using UnityEngine;
using System.Collections.Generic;
using GridEngine.UI;

namespace GridEngine.Core {
	using UI;
	public class TurnExecutionManager : USingleton<TurnExecutionManager>
	{
		private UnitSegment? actingUnitSegment = null;
		private TurnController turnController;
		
		protected override void Awake() {
			base.Awake();
			turnController = new TurnController();
		}
		
		public void SignalProgressTurn() {
			TurnEnd?.Invoke(actingUnitSegment.faction, actingUnitSegment);
			int currentTurn;
			(actingUnitSegment,currentTurn)  = turnController.AdvanceTurn();
			foreach (var unit in actingUnitSegment.Units)
			{
				unit.ResetAp();
			}
			GameLog.Instance.Log($"Turn {currentTurn}");
			TurnStart?.Invoke(actingUnitSegment.faction, actingUnitSegment);
		}
		
		public event System.Action CombatStart;
		public event System.Action<UnitFaction, UnitSegment> TurnStart;
		public event System.Action<UnitFaction, UnitSegment> TurnEnd;
		
		/// <summary>
		/// Called on combat start.
		/// Gets acting units, initializes turn order, 
		/// Signals start to interested parties
		/// </summary>
		public void StartEncounter(IList<Unit> participants) {
			turnController.Setup(participants);
			actingUnitSegment = turnController.GetCurrentTurnUnits();
			
			Log.Debug($"Combat start. Faction:{actingUnitSegment.faction}");
			
			
			GameLog.Instance.Log("Combat start");
			GameLog.Instance.Log($"Turn 1");
			CombatStart?.Invoke();
			TurnStart?.Invoke(actingUnitSegment.faction, actingUnitSegment);
		}
		
		public void ResetEncounter() {
			TurnEnd?.Invoke(actingUnitSegment.faction, actingUnitSegment);
			turnController.Reset();
		}
	}
}

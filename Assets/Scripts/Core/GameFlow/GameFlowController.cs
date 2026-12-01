using UnityEngine;
using System.Collections.Generic;

namespace GridEngine.Core{
	public class GameFlowController : USingleton<GameFlowController>
	{
		public List<Unit> EncounterUnits;
		
		[ContextMenu("Start Encounter Test")]
		public void TestEncounter() {
			StartEncounter();
		}
		
		public void StartEncounter(){
			TurnExecutionManager.Instance.StartEncounter(EncounterUnits);
		}
		
		public void ResetEncounter() {
			TurnExecutionManager.Instance.ResetEncounter();
		}
	}
}

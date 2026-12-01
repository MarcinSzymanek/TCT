using GridEngine.UI;
using UnityEngine;

namespace GridEngine.Core {
	public class PlayerUnitSelector : USingleton<PlayerUnitSelector>
	{
		[SerializeField]
		Unit selectedActor = null;
		Unit secondarySelection = null;
		UnitSegment selectableSegment = null;
		[SerializeField]
		Unit highlightedSelection = null;
	
		bool canSelect = false;
	
		public event System.Action<Unit> UnitSelectedEvent;
		public event System.Action UnitDeselectedEvent;
		
		public event System.Action<Core.Pos2, Unit> UnitHighlightedEvent;
		public event System.Action<Unit> SecondaryUnitSelected;
		
		public event System.Action<UnitSegment> PlayerTurnStart;
		public event System.Action PlayerTurnEnd;
		
		protected override void OnEnable() {
			base.OnEnable();
			CursorTileChecker.Instance.Subscribe(ChangeHighlighted);
			TurnExecutionManager.Instance.TurnStart += OnTurnStart;
			TurnExecutionManager.Instance.TurnEnd += OnTurnEnd;
			PlayerInputController.Instance.SelectEvent += SelectHighlightedUnit;
		}
		
		protected override void OnDisable() {
			UnitSelectedEvent = null;
			UnitHighlightedEvent = null;
			SecondaryUnitSelected = null;
			if (TurnExecutionManager.Instance != null)
			{
				TurnExecutionManager.Instance.TurnStart -= OnTurnStart;
				TurnExecutionManager.Instance.TurnEnd -= OnTurnEnd;
			}
			if(PlayerInputController.Instance != null)
				PlayerInputController.Instance.SelectEvent -= SelectHighlightedUnit;
			base.OnDisable();
		}
		
		private void OnTurnStart(UnitFaction faction, UnitSegment segment) {
			if(faction == UnitFaction.Player) {
				selectableSegment = segment;
				foreach (var unit in selectableSegment.Units)
				{
					Debug.Log(unit.Name);
				}
				secondarySelection = null;
				SetCanSelect(true);
				PlayerTurnStart?.Invoke(segment);
			}
		}
		
		private void OnTurnEnd(UnitFaction faction, UnitSegment segment) {
			if(faction == UnitFaction.Player) {
				selectableSegment = null;
				selectedActor = null;
				secondarySelection = null;
				SetCanSelect(false);
				UnitDeselectedEvent?.Invoke();
				PlayerTurnEnd?.Invoke();
			}
		}
		
		private void SetCanSelect(bool value) {
			canSelect = value;
		}

		public void EnableSelection()
		{
			canSelect = true;
		}
		public void DisableSelection()
		{
			canSelect = false;
		}

		public void ChangeHighlighted(Core.Pos2 pos, Unit unit) {
			highlightedSelection = unit;
			UnitHighlightedEvent?.Invoke(pos, unit);
		}
		
		public void SelectHighlightedUnit() {
			if(selectableSegment == null || !canSelect) return;
			if(highlightedSelection != null) {
				if(highlightedSelection == selectedActor) return;
				if(selectableSegment.Units.Contains(highlightedSelection)) {
					// MovementSystem should subscribe, calculate moves
					// UI should update: Display what is selected somewhere
					selectedActor = highlightedSelection;
					UnitSelectedEvent?.Invoke(highlightedSelection);
				}
				else
				{
					if (highlightedSelection == secondarySelection) return;
					secondarySelection = highlightedSelection;
					SecondaryUnitSelected?.Invoke(secondarySelection);
				}
			} 
		}

		// Used by UI selection panel
		public void SelectUnit(Unit unit)
		{
			if(selectableSegment == null || !canSelect) return;
			if (!selectableSegment.Units.Contains(unit)) return;
			selectedActor = unit;
			UnitSelectedEvent?.Invoke(unit);
		}
	}
}

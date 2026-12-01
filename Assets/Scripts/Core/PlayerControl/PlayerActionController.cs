using System.Collections.Generic;
using Core.Abilities;
using GridEngine.Core;
using GridEngine.Core.Pathfinding;
using GridEngine.Tiles;
using UnityEngine;

namespace Core.PlayerControl{
	/// <summary>
	/// Main logic driver for player interacting with his units.
	/// Queues up UI preview elements and unit actions to be executed
	/// </summary>
	public class PlayerActionController : USingleton<PlayerActionController>
	{
		[SerializeField]
		private Unit selected;
		[SerializeField]
		private TilemapHighlight movementTileHighlight;

		private Pos2? reachablePosition;

		private bool enabled = true;
		
		public ActionProcessor actionProcessor;
		
		private bool canIssueCommands = false;
		private bool actionProcessing = false;
		
		public event System.Action ActionStarted;
		public event System.Action ActionFinished;
		
		protected override void OnEnable() {
			base.OnEnable();
			PlayerUnitSelector.Instance.UnitSelectedEvent += OnUnitSelected;
			PlayerUnitSelector.Instance.UnitDeselectedEvent += OnUnitDeselected;
			PlayerUnitSelector.Instance.PlayerTurnEnd += OnUnitDeselected;
			
			actionProcessor.ActionFinished += OnActionFinished;
		}

		protected override void OnDisable()
		{
			if (PlayerUnitSelector.Instance != null)
			{
				PlayerUnitSelector.Instance.UnitSelectedEvent -= OnUnitSelected;
				PlayerUnitSelector.Instance.UnitDeselectedEvent -= OnUnitDeselected;
				PlayerUnitSelector.Instance.PlayerTurnEnd -= OnUnitDeselected;
			}
			
			actionProcessor.ActionFinished -= OnActionFinished;
			
			base.OnDisable();
		}
		
		public void TriggerMovement(Queue<AStarNode> path)
		{
			if(!enabled || !canIssueCommands || actionProcessing) return;
			var animation = new MoveAnimation(selected, path);
			actionProcessor.AddAction(new MoveAction(path, selected, animation), animation);
			canIssueCommands = false;
			actionProcessing = true;
			ActionStarted?.Invoke();
			actionProcessor.Play();
		}

		public void TriggerAbility(Ability ability)
		{
			
		}

		private void OnActionFinished()
		{
			Debug.Log("Action finished");
			if (selected != null)
			{
				actionProcessing = false;
				canIssueCommands = true;
				ActionFinished?.Invoke();
			}			
		}

		private void OnUnitSelected(Unit unit)
		{
			Debug.Log($"Unit selection updated: {unit.name}");
			selected = unit;
			reachablePosition = null;
			if (actionProcessing)
			{
				Debug.Log("Action processing, leaving");
				return;
			}
			canIssueCommands = true;
		}

		
		private void OnUnitDeselected() {
			movementTileHighlight.ClearHighlighted();
			reachablePosition = null;
			selected = null;
			canIssueCommands = false;
		}

		private void Reset()
		{
			selected = null;
			actionProcessing = false;
			canIssueCommands = false;
			movementTileHighlight.ClearHighlighted();
			reachablePosition = null;
		}
		
	}
	
}

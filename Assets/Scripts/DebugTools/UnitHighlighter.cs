using UnityEngine;

namespace GridEngine.DebugTools {
	using GridEngine.Core;
	using GridEngine.Shaders;
	
	public class UnitHighlighter : MonoBehaviour
	{
		[SerializeField]
		private HighlightEffect? cursorHighlight = null;
		[SerializeField]
		private HighlightEffect? selectedHighlight = null;
		
		// Start is called once before the first execution of Update after the MonoBehaviour is created
		void OnEnable()
		{
			PlayerUnitSelector.Instance.UnitHighlightedEvent += OnCursorUnitChange;
			PlayerUnitSelector.Instance.UnitSelectedEvent += OnUnitSelected;
			PlayerUnitSelector.Instance.UnitDeselectedEvent += () => OnUnitSelected(null);
		}
		void OnDisable()
		{
			if(PlayerUnitSelector.Instance != null)
				PlayerUnitSelector.Instance.UnitHighlightedEvent -= OnCursorUnitChange;
		}

		private void OnUnitSelected(Unit? unit) {
			if(selectedHighlight != null) {
				selectedHighlight.On = false;
			}

			if (unit == null)
			{
				selectedHighlight = null;
				return;
			}
			selectedHighlight = unit.GetComponent<HighlightEffect>();
			if(selectedHighlight != null) {
				selectedHighlight.On = true;
			}
		}

		private void OnCursorUnitChange(Core.Pos2 pos, Unit? unit) {
			if(cursorHighlight != null && cursorHighlight != selectedHighlight) {
				cursorHighlight.On = false;
			}

			if (unit == null)
			{
				if (cursorHighlight == null || cursorHighlight == selectedHighlight) return;
				cursorHighlight.On = false;
				cursorHighlight = null;
				return;
			}
			cursorHighlight = unit.GetComponent<HighlightEffect>();
			if(cursorHighlight != null) {
				cursorHighlight.On = true;
			}
		}
		
	}
}

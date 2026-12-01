using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Linq;

using PlayerInput = UnityEngine.InputSystem.PlayerInput;
namespace GridEngine.Core {
	using Input;
	using ScrollDir = InputHelpers.ScrollDirection;
	
	public class PlayerInputController : USingleton<PlayerInputController>
	{
		[SerializeField]
		public event System.Action SelectEvent;
		public event System.Action MouseScrollUp;
		public event System.Action MouseScrollDown;
		public event System.Action<Vector2> CameraPan;
		public event System.Action Escape;
		public event System.Action RightClick;
		
		private InputActions actions;
		
		private bool CameraIsMoving = false;
		
		void Awake() {
			base.Awake();
			actions = new InputActions();
		
			var tacticalActionMap = actions.TacticalCombatMap;
			
			tacticalActionMap.Select.performed += ctx => Select();
			
			tacticalActionMap.CameraPan.performed += ctx => {
				HandleCameraPan(ctx.ReadValue<Vector2>());
			};
			
			tacticalActionMap.CameraPan.canceled += ctx => {
				HandleCameraPan(Vector2.zero);
			};
			
			tacticalActionMap.Scroll.performed += ctx => {
				ScrollDir direction;
				if(ctx.ReadValue<Vector2>().y > 0) {
					direction = ScrollDir.UP;
				}
				else {
					direction = ScrollDir.DOWN;
				}
				HandleMouseScroll(direction);
			};

			actions.TacticalCombatMap.Escape.performed += ctx =>
			{
				Escape?.Invoke();
			};

			actions.TacticalCombatMap.RightClick.performed += ctx =>
			{
				RightClick?.Invoke();
			};
			
			actions.TacticalCombatMap.Enable();
		}
		
		private void Select() {
			SelectEvent?.Invoke();
		}

		private ScrollableUI? CheckForScrollableUI() {
			var objects = InputHelpers.GetUIObjectsUnderMouse();
			foreach(var go in objects) {
				if(go.TryGetComponent<ScrollableUI>(out var component)) {
					return component;
				}
			}
			
			return null;
		}
		
		private void HandleCameraPan(Vector2 direction) {
			CameraIsMoving = true;
			CameraPan?.Invoke(direction);
		}
		
		private void HandleMouseScroll(ScrollDir direction) {
			if(OnMouseScrollUI(direction)) { 
				return;
			}
			switch(direction) {
			case ScrollDir.DOWN:
				MouseScrollDown?.Invoke();
				break;
			case ScrollDir.UP:
				MouseScrollUp?.Invoke();
				break;
			}
		}
		
		private bool OnMouseScrollUI(ScrollDir direction) {
			var scrollableUI = CheckForScrollableUI();
			if(scrollableUI != null) {
				switch(direction) {
				case ScrollDir.DOWN:
					scrollableUI.OnUIScrollDown();
					break;
				case ScrollDir.UP:
					scrollableUI.OnUIScrollUp();
					break;
				}
				return true;
			}
			
			return false;
		}
	}
	
	public static class InputHelpers {
		public static bool MouseIsOverUI() {
			return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
		}
		
		public static IEnumerable<GameObject> GetUIObjectsUnderMouse()
		{
			PointerEventData pointerData = new PointerEventData(EventSystem.current);
			pointerData.position = UnityEngine.Input.mousePosition;
			
			List<RaycastResult> results = new List<RaycastResult>();
			EventSystem.current.RaycastAll(pointerData, results);
			
			return results.Select(x => x.gameObject); 
		}
		
		public enum ScrollDirection {
			UP,
			DOWN
		}
	}
}

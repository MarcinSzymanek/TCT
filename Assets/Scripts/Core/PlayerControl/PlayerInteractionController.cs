using Core.Abilities;
using GridEngine.Core;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Unit = GridEngine.Core.Unit;

namespace Core.PlayerControl
{
    /// <summary>
    /// Keeps track of interaction state: Targeting, Movement and ActionExecuting
    /// Redirects input to the correct system
    /// </summary>
    public class PlayerInteractionController : USingleton<PlayerInteractionController>
    {
        private InteractionState state = InteractionState.Movement;
        private IInputHandler activeInputHandler;
        private MovementInputHandler movementInputHandler;
        private TargetingInputHandler targetingInputHandler;
        private NoOpInputHandler noopInputHandler;
        private Unit selectedUnit = null;
        
        protected override void Awake()
        {
            movementInputHandler = new MovementInputHandler();
            targetingInputHandler = new TargetingInputHandler();
            noopInputHandler = new NoOpInputHandler();
            activeInputHandler = movementInputHandler;
            
            base.Awake();
            PlayerInputController.Instance.SelectEvent += OnSelect;
            PlayerInputController.Instance.Escape += OnEscape;
            PlayerInputController.Instance.RightClick += OnRightClick;
            
            PlayerUnitSelector.Instance.UnitSelectedEvent += OnUnitSelected;
            PlayerActionController.Instance.ActionStarted += OnActionStarted;
            PlayerActionController.Instance.ActionFinished += OnActionEnded;
        }

        private void OnUnitSelected(Unit unit)
        {
            activeInputHandler.Deactivate();
            selectedUnit = unit;
            if (state == InteractionState.NoOp) return;
            
            SwitchInteractionState(InteractionState.Movement);
        }

        private void OnSelect()
        {
            activeInputHandler.Select();
        }

        private void OnRightClick()
        {
            activeInputHandler.RightClick();
        }

        private void OnEscape()
        {
            activeInputHandler.Escape();
        }

        private void OnActionStarted()
        {
            SwitchInteractionState(InteractionState.NoOp);
        }

        private void OnActionEnded()
        {
            SwitchInteractionState(InteractionState.Movement);
        }

        public void TargetAbility(Ability ability)
        {
            SwitchInteractionState(InteractionState.Targeting);
            
        }

        public void SwitchInteractionState(InteractionState newState)
        {
            Debug.Log($"Switch interaction state: {newState}");
            activeInputHandler.Deactivate();
            state = newState;
            switch (state)
            {
                case(InteractionState.Movement):
                    activeInputHandler = movementInputHandler;
                    break;
                case(InteractionState.Targeting):
                    activeInputHandler = targetingInputHandler;
                    break;
                case(InteractionState.NoOp):
                    activeInputHandler = noopInputHandler;
                    break;
            }
            activeInputHandler.Activate(selectedUnit);
        }

        public enum InteractionState
        {
            Movement,
            Targeting,
            NoOp
        }
    }

}
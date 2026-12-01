using Core.Abilities;
using GridEngine.Core;

namespace Core.PlayerControl
{
    public class MovementInputHandler : IInputHandler
    {
        public void Activate(Unit unit)
        {
            PlayerMovementController.Instance.Activate(unit);
        }

        public void Deactivate()
        {
            PlayerMovementController.Instance.Deactivate();
        }
        public void Select()
        {
            PlayerMovementController.Instance.Select();
        }

        public void RightClick()
        {
        }

        public void Escape()
        {
        }
    }
    public class TargetingInputHandler : IInputHandler
    {
        public void Activate(Unit unit)
        {
            PlayerTargeting.Instance.Activate(unit);
            PlayerUnitSelector.Instance.DisableSelection();
        }
        public void Deactivate()
        {
            PlayerTargeting.Instance.Deactivate();
            PlayerUnitSelector.Instance.EnableSelection();
        }
        public void Select()
        {
            PlayerTargeting.Instance.Select();
        }

        public void RightClick()
        {
            Cancel();
        }

        public void Escape()
        {
            Cancel();
        }

        private void Cancel()
        {
            PlayerTargeting.Instance.Deactivate();
            PlayerInteractionController.Instance.SwitchInteractionState(PlayerInteractionController.InteractionState.Movement);
        }
        
        public void StartTargeting(Ability ability)
        {
            PlayerTargeting.Instance.StartTargeting(ability);
        }
    }
    
    public class NoOpInputHandler : IInputHandler
    {
        public void Activate(Unit unit)
        {
        }
        public void Deactivate()
        {
        }
        public void Select()
        {
        }

        public void RightClick()
        {
        }

        public void Escape()
        {
        }
    }
    
    
}
using GridEngine.Core;

namespace Core.PlayerControl
{
    public interface IInputHandler
    {
        void Activate(Unit unit);
        void Deactivate();
        void Select();
        void RightClick();
        void Escape();
    }
}
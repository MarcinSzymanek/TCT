using GridEngine.Core;
using UnityEngine;

namespace Core.CameraControls
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private CameraFollowActor cameraFollowActor;
        [SerializeField] private CameraKeyPan cameraPlayerKeys;
        [SerializeField] private CameraMode cameraMode = CameraMode.PlayerControlled;
        [SerializeField] private bool followActorEnabled = true;
    
        void OnEnable()
        {
            ActionProcessor.Instance.ActionStarted += OnActionStarted;
            ActionProcessor.Instance.ActionFinished += OnActionFinished;
        }

        void OnDisable()
        {
            if (ActionProcessor.Instance == null) return;
            ActionProcessor.Instance.ActionStarted -= OnActionStarted;
            ActionProcessor.Instance.ActionFinished -= OnActionFinished;
        }

        void Start()
        {
            cameraFollowActor = GetComponent<CameraFollowActor>();
            cameraPlayerKeys = GetComponent<CameraKeyPan>();
        }

        private enum CameraMode
        {
            PlayerControlled,
            FollowAction
        }

        private void OnActionStarted(Unit unit)
        {
            if (!followActorEnabled) return;
            cameraMode = CameraMode.FollowAction;
            cameraFollowActor.StartFollowing(unit);
            cameraPlayerKeys.Deactivate();
        }

        private void OnActionFinished()
        {
            if (!followActorEnabled) return;
            cameraMode = CameraMode.PlayerControlled;
            cameraFollowActor.StopFollowing();
            cameraPlayerKeys.Activate();
        }
    }
}

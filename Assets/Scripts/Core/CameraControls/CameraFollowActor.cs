using GridEngine.Core;
using Unity.Cinemachine;
using UnityEngine;

namespace Core.CameraControls
{
	public class CameraFollowActor: MonoBehaviour
	{
		[SerializeField]
		private Unit followedActor = null;

		[SerializeField] private bool isFollowing = false;

		[SerializeField] private CinemachineCamera cameraPlayerControls;	
		[SerializeField] private CinemachineCamera cameraActor;

		private CinemachineFollow cameraFollowComponent;
	
		[SerializeField] private Transform playerCameraTarget;

		void Awake()
		{
			cameraFollowComponent = cameraActor.GetComponent<CinemachineFollow>();
		}
		
		void Update()
		{
			if (isFollowing)
			{
				playerCameraTarget.transform.position = Camera.main.transform.position;
			}
		}
	
		public void StartFollowing(Unit unit)
		{
			cameraActor.Target.TrackingTarget = unit.transform;
			cameraActor.Priority = 10;
			followedActor = unit;
			isFollowing = true;
		}
	
		public void StopFollowing()
		{
			cameraActor.Priority = 0;
			followedActor = null;
			isFollowing = false;
		}

	}
}

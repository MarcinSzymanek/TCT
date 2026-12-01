using GridEngine.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Core.CameraControls {
	public class CameraKeyPan : MonoBehaviour
	{
		private new Camera camera;
		[SerializeField] private PixelPerfectCamera ppcamera;
		
		public Transform cameraTf;
		
		private int currentZoomLevel;
		private const int defaultZoomLevel = 15;
		private float ZoomFactor => (float)defaultZoomLevel / currentZoomLevel;
		
		private float[] accelSpeedArray;
		private float[] decelSpeedArray;
		
		
		[SerializeField]
		private bool isActive = true;
		
		[SerializeField]
		private float panMaxSpeed = 2f;
		private float currentSpeed;
		[SerializeField]
		private int framesTillMaxSpeed = 5;
		
		private int accelFrames = 0;
		
		private Vector3 direction;
		private Vector3 lastDirection;
		
		private Acceleration accelerationState = Acceleration.Stop;
		
		void Awake() {
			camera = Camera.main;
			ppcamera = camera.GetComponent<PixelPerfectCamera>();
			if(ppcamera == null) ppcamera = camera.gameObject.AddComponent<PixelPerfectCamera>();
			
			currentZoomLevel = ppcamera.assetsPPU;
			
			// Calculate speed values
			accelSpeedArray = new float[framesTillMaxSpeed + 1];
			decelSpeedArray = new float[framesTillMaxSpeed + 1];
			for(int i = 0; i < framesTillMaxSpeed + 1; i++) {
				accelSpeedArray[i] = Mathf.Lerp(0, panMaxSpeed, (float)i/framesTillMaxSpeed);
				decelSpeedArray[i] = Mathf.Lerp(panMaxSpeed, 0, (float)i/framesTillMaxSpeed);
			}
		}
		
		void Start() {
			PlayerInputController.Instance.CameraPan += HandleCameraMovement;
		}

		public void Activate()
		{
			isActive = true;
		}

		public void Deactivate()
		{
			isActive = false;
		}
		
		void FixedUpdate() {
			if(!isActive) return;
			if(accelerationState == Acceleration.Stop) return;
			currentZoomLevel = ppcamera.assetsPPU;
			MoveCamera();
		}
		
		void HandleCameraMovement(Vector2 direction) {
			Acceleration oldAccelState = accelerationState;
			if(direction != Vector2.zero) {
				this.direction = direction;
				accelerationState = Acceleration.Accelerate;
			}
			else accelerationState = Acceleration.Decelerate;
			if(oldAccelState != accelerationState) accelFrames = 0;
		}
		
		private void MoveCamera() {
			currentSpeed = accelerationState == Acceleration.Accelerate? Mathf.Lerp(0, panMaxSpeed,  accelSpeedArray[accelFrames]) :
				decelSpeedArray[accelFrames];
			
			cameraTf.position += direction * Time.fixedDeltaTime * (currentSpeed * ZoomFactor);
			
			UpdateFrames();
		}
		
		private void UpdateFrames() {
			if(accelFrames < framesTillMaxSpeed) accelFrames++;
			if(accelFrames == framesTillMaxSpeed && accelerationState == Acceleration.Decelerate) {
				accelerationState = Acceleration.Stop;
			} 
		}
		
		private enum Acceleration {
			Accelerate,
			Decelerate,
			Stop
		}
	}
	
}

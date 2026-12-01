using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GridEngine.Core {
	using Input = UnityEngine.Input;
	
	public class CameraMousePan : MonoBehaviour
	{
		Camera camera;
		[SerializeField]
		PixelPerfectCamera ppcamera;
		Transform cameraTf;
		
		[SerializeField]
		private float speedFactor = 0.5f;
		
		[SerializeField]
		private int MIN_ZOOM_LEVEL;
		[SerializeField]
		private int MAX_ZOOM_LEVEL;
		private int defaultZoomSpeed = 1;
		
		private int currentZoomLevel;
		private static int defaultZoomLevel = 15;
		private float zoomFactor => (float)defaultZoomLevel / currentZoomLevel;
		
		// These should scale with windows resolution
		float baseBoundsOffset = 0.07f;
		(float, float) bounds;
		(float, float) boundsy;
		
		[SerializeField]
		private bool isActive = true;
		
		void Awake() {
			bounds = (baseBoundsOffset, 1 - baseBoundsOffset);
			camera = Camera.main;
			
			cameraTf = camera.transform;
			float height = Screen.height;
			float width = Screen.width;
			float windowHeightRatio	= height/width;
			boundsy = (1/windowHeightRatio * baseBoundsOffset, 1 - (1/windowHeightRatio * baseBoundsOffset)); 
			Debug.Log($"Camera scroll screen bounds y: {windowHeightRatio}");
			
			// Scroll Wheel zoom
			ppcamera = camera.GetComponent<PixelPerfectCamera>();
			if(ppcamera == null) ppcamera = camera.gameObject.AddComponent<PixelPerfectCamera>();
			PlayerInputController.Instance.MouseScrollDown += () => HandleZoom(ZoomValue.ZOOM_IN);
			PlayerInputController.Instance.MouseScrollUp += () => HandleZoom(ZoomValue.ZOOM_OUT);
			// PlayerInputController.Instance.SelectEvent += () => Log.Debug($"zoom level: {currentZoomLevel}, zoom factor: {zoomFactor}, scroll speed: {speedFactor}");
			
			
			currentZoomLevel = ppcamera.assetsPPU;
		}
	
		void FixedUpdate() {
			if(!isActive) return;
			var mousePos = UnityEngine.Input.mousePosition;
			var stvp = camera.ScreenToViewportPoint(mousePos);
			if(stvp.x < bounds.Item1 && stvp.x >= 0) {
				// Move camera left
				cameraTf.position += Vector3.left * Time.fixedDeltaTime * (speedFactor * zoomFactor);
			}
			else if(stvp.x > bounds.Item2 && stvp.x <= 1f) {
				// Move camera right
				cameraTf.position += Vector3.right * Time.fixedDeltaTime * (speedFactor * zoomFactor);
			}
			if(stvp.y < boundsy.Item1 && stvp.y >= 0) {
				// Move camera down
				cameraTf.position += Vector3.down * Time.fixedDeltaTime * (speedFactor * zoomFactor);
			}
			else if(stvp.y > boundsy.Item2 && stvp.y <= 1f) {
				// Move camera up
				cameraTf.position += Vector3.up * Time.fixedDeltaTime * (speedFactor * zoomFactor);
			
			}
		}
		
		private void HandleZoom(ZoomValue value) {
			if(value == ZoomValue.ZOOM_IN) {
				if(ppcamera.assetsPPU >= MIN_ZOOM_LEVEL) {
					ppcamera.assetsPPU -= defaultZoomSpeed;
					currentZoomLevel = ppcamera.assetsPPU;
				}
				return;
			}
			if(ppcamera.assetsPPU <= MAX_ZOOM_LEVEL){
				ppcamera.assetsPPU += defaultZoomSpeed;
				currentZoomLevel = ppcamera.assetsPPU;
			}
		}
		
		private void MoveCamera(Directions dir) {
			switch (dir) {
			case Directions.Down:
				break;
			case Directions.Up: 
				break;
			case Directions.Left: 
				break;
			case Directions.Right: 
				break;
			}
		}
		
		private enum ZoomValue {
			ZOOM_IN,
			ZOOM_OUT
		}
	}
	
}

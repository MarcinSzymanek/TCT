using UnityEngine;

namespace GridEngine.Core {
	
	public abstract class USingleton<T> : MonoBehaviour where T: MonoBehaviour
	{
		private static T instance;
		private static bool isApplicationQuitting = false;

		public static T Instance {
			get {
				if(isApplicationQuitting) {
					Debug.LogWarning($"[Singleton] Instance '{typeof(T)}' already destroyed on application quit.");
					return null;
				}

				if(instance == null) {
					instance = GameObject.FindFirstObjectByType<T>();
					if(instance == null) {
						GameObject singletonObj = new GameObject(typeof(T).Name);
						instance = singletonObj.AddComponent<T>();
					}
				}
				return instance;
			}
		}
	
		protected virtual void OnEnable() {}
		protected virtual void OnDisable() {}

		protected virtual void Awake() {
			// Prevent duplicates if a scene already has an instance
			if(instance != null && instance != this) {
				Destroy(gameObject);
			}
		}
		
		protected virtual void Start() {}
    
    
		protected virtual void OnDestroy() {
			if(instance == this) {
				instance = null;
			}
		}
	
		protected virtual void OnApplicationQuit() {
			isApplicationQuitting = true;
		}
	}
}

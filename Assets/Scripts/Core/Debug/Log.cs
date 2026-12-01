using UnityEngine;

namespace GridEngine {
	
	public static class Log
	{
		private static bool active = true;
	
		public static void SetLogging(bool value) {
			active = value;
		}
	
		public static void Debug(string message) {
			UnityEngine.Debug.Log(message);
		}
	}
}

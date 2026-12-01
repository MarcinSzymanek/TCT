using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using System.Text;

namespace GridEngine.UI {
	using Core;
	
	public class GameLog : USingleton<GameLog>
	{
		private static int maxLines = 300;
		private static int maxLineLength = 256;
		
		[SerializeField]
		private TextMeshProUGUI tmpro;
		private char [,] lineBuffer;
		private StringBuilder sb;
		
		private int index;
		private int count;
		
		private static readonly float updateInterval = 0.1f;
		private float updateTimer;
		
		private bool dirty = false;

		void LateUpdate() {
			updateTimer += Time.deltaTime;
			if(updateTimer > updateInterval) {
				UpdateLog();
				updateTimer = 0;
			}
		}

		void Awake() {
			base.Awake();
			lineBuffer = new char [maxLines, maxLineLength];
			sb = new StringBuilder(maxLines * maxLineLength);
			index = 0;
			count = 0;
		}
		
		void Start() {
			base.Start();
		}
		
			
		
		// TODO: Use 1D array instead of 2D array and measure performance differences
		public void Log(string message) {
			if(message.Length > maxLineLength) {
				Debug.LogError($"Log string too long: ${message}");
				return;
			}
			
			int lineLen = 0;
			for (int i = 0; i < message.Length; i++) {
				lineBuffer[index, i] = message[i];
				lineLen++;
			}
			
			
			lineBuffer[index, lineLen] = '\0';

			if(count < maxLines) count++;
			Debug.Log($"Linebuffer count:{count}");
			index++;
			if(index >= maxLines) index = 0;
			
			dirty = true;
		}
		
		public void UpdateLog() {
			if(!dirty) return;
			Debug.Log("Updating Log");
			sb.Clear();
			for(int i = 0; i < count; i++) {
				int len = 0;
				while (lineBuffer[i, len] != '\0') len++;
				for(int j = 0; j < len; j++) {
					// GridEngine.Log.Debug($"Adding char: {lineBuffer[i, j]}");
					sb.Append(lineBuffer[i, j]);
				}
				sb.AppendLine();
			}
			
			tmpro.text = sb.ToString();
			dirty = false;
		}
	}
}

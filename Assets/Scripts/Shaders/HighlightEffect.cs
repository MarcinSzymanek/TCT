using GridEngine.Core;
using UnityEngine;

namespace GridEngine.Shaders{
	public class HighlightEffect : MonoBehaviour
	{
		private MaterialPropertyBlock matProperties;
		private SpriteRenderer spriteRenderer;
		[SerializeField]
		private bool on;

		public Color HighlightColor;
		public Color Color {
			set {
				matProperties.SetColor("_Color", value);
				spriteRenderer.SetPropertyBlock(matProperties);
			}
		}
	
		public float Strength {
			set {
				matProperties.SetFloat("_Thickness", value);
				spriteRenderer.SetPropertyBlock(matProperties);
			}
		}
	
		public bool On {
			set {
				matProperties.SetFloat("_HighlightOn", value? 1f : 0f);
				spriteRenderer.SetPropertyBlock(matProperties);
				on = value;
			}
		}
		
		public float TexelWidth {
			set {
				matProperties.SetFloat("_TexelWidth", value);	
			}
		}
		
		public float TexelHeight {
			set {
				matProperties.SetFloat("_TexelHeight", value);	
			}
		}
	
		void Awake() {
			matProperties = new MaterialPropertyBlock();
			spriteRenderer = GetComponent<SpriteRenderer>();
			var spriteRect = spriteRenderer.sprite.rect;
			TexelWidth = 1/spriteRect.width;
			TexelHeight = 1/spriteRect.height;
			var unit = GetComponent<Unit>();
			if (unit.Faction == UnitFaction.Monsters) Color = GlobalProperties.Instance.EnemyHighlightColor;
			else Color = GlobalProperties.Instance.FriendlyHighlightColor;
		}
	
		public void Enable() {
			On = true;
		}
	
		public void Disable() {
			On = false;
		}
	}
}

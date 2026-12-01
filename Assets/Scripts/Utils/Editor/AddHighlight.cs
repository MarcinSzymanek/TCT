#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace GridEngine.DebugTools{
	using GridEngine.Shaders;
	public static class AddHighlightUnitShaderEditor
	{
		public static void AddHighlightShader(GameObject go)
		{
			var renderer = go.GetComponent<SpriteRenderer>();
			if (renderer == null)
			{
				renderer = go.AddComponent<SpriteRenderer>();
			}
			else {
				//Undo.RecordObject(renderer, "Changed Sprite Renderer");
			}
			var shaderMat = AssetDatabase.LoadAssetAtPath<Material>(Constants.HIGHLIGHT_SHADER_PATH);
			renderer.sharedMaterial = shaderMat;
			SortingLayerHelper.SetRendererLayer(renderer, SortingLayerEnum.PROPS);
			
			Undo.AddComponent<HighlightEffect>(go);
		}
		
		[MenuItem("GameObject/Game/AddHighlightShader", false, 10)]
		public static void AddHighlightShaderMenu()
		{
			GameObject? go = Selection.activeGameObject;
			if(go == null) {
				UnityEngine.Debug.LogWarning("Cannot add shader: No GameObject selected.");
				return;
			}
			AddHighlightShader(go);
		}
	}
}
#endif
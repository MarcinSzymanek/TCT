#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Linq;

namespace GridEngine.DebugTools
{
	[CustomEditor(typeof(SpriteRenderer))]
	[CanEditMultipleObjects]
	public class CustomGameObjectInspectorWindow : Editor
	{
		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			SerializedProperty spriteProp = serializedObject.FindProperty("m_Sprite");
			SerializedProperty colorProp = serializedObject.FindProperty("m_Color");
			SerializedProperty flipXProp = serializedObject.FindProperty("m_FlipX");
			SerializedProperty flipYProp = serializedObject.FindProperty("m_FlipY");
			SerializedProperty drawModeProp = serializedObject.FindProperty("m_DrawMode");
			SerializedProperty maskInteractionProp = serializedObject.FindProperty("m_MaskInteraction");
			SerializedProperty sortingLayerProp = serializedObject.FindProperty("m_SortingLayerID");
			SerializedProperty sortingOrderProp = serializedObject.FindProperty("m_SortingOrder");
			SerializedProperty materialProp = serializedObject.FindProperty("m_Materials.Array.data[0]");

			EditorGUILayout.PropertyField(spriteProp);
			
			EditorGUILayout.PropertyField(colorProp);
			EditorGUILayout.PropertyField(flipXProp);
			EditorGUILayout.PropertyField(flipYProp);
			EditorGUILayout.PropertyField(drawModeProp);
			EditorGUILayout.PropertyField(maskInteractionProp);
			EditorGUILayout.PropertyField(materialProp, new GUIContent("Material"));
			
			int currentLayerID = sortingLayerProp.intValue;
			string[] layerNames = SortingLayer.layers.Select(x => x.name).ToArray();

			// Map names to IDs
			int currentIndex = System.Array.FindIndex(layerNames, name =>
				SortingLayer.NameToID(name) == currentLayerID
			);

			int selectedIndex = EditorGUILayout.Popup("Sorting Layer", currentIndex, layerNames);
			sortingLayerProp.intValue = SortingLayer.NameToID(layerNames[selectedIndex]);
			
			EditorGUILayout.PropertyField(sortingOrderProp);

			serializedObject.ApplyModifiedProperties();
			
			//DrawDefaultInspector();
			
			// Add a custom GridEngine section
			EditorGUILayout.Space();
			EditorGUILayout.LabelField("GridEngine Tools", EditorStyles.boldLabel);
			EditorGUILayout.BeginVertical("box");

			if (GUILayout.Button("Add Highlight Shader"))
			{
				foreach (var obj in targets)
				{
					GameObject go = ((SpriteRenderer) target).gameObject;
					if (go != null)
					{
						Undo.RecordObject(go, "Add highlight shader");
						AddHighlightUnitShaderEditor.AddHighlightShader(go);
						EditorUtility.SetDirty(obj);
					}
				}
			}

			EditorGUILayout.EndVertical();
		}
	}
}
#endif
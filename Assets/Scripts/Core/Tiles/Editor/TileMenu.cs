using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;

public static class TileMenu
{
	[MenuItem("Assets/Create/Grid/Tiles/Unity Tile")] // same menu path root
	public static void CreatePlainTile()
	{
		// Create a plain Unity Tile asset
		Tile tile = ScriptableObject.CreateInstance<Tile>();


		string path = AssetDatabase.GetAssetPath(Selection.activeObject);

		if (!string.IsNullOrEmpty(path) && !System.IO.Directory.Exists(path))
		{
			path = System.IO.Path.GetDirectoryName(path);
		}

		// Create asset with default name
		path = AssetDatabase.GenerateUniqueAssetPath($"{path}/NewUnityTile.asset");

		AssetDatabase.CreateAsset(tile, path);
		AssetDatabase.SaveAssets();

		EditorUtility.FocusProjectWindow();
		Selection.activeObject = tile;
	}
}

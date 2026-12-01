using UnityEngine;
using UnityEditor;
using System.IO;
using System.Reflection;

public static class ScriptShortcut
{
	[MenuItem("Create/CreateScript %n")]
	private static void CreateScriptInCurrentFolder()
	{
		string path = GetEditorFocusDirectory();
		Debug.Log("Path:" + path);
			
		string scriptName = "NewScript.cs";
		string assetPath = AssetDatabase.GenerateUniqueAssetPath(Path.Combine(path, scriptName));
		
		string contents = 
@"using UnityEngine;
			
namespace GridEngine{
	public class NewScript : MonoBehaviour
	{
	}
			}";
		File.WriteAllText(assetPath, contents);
		AssetDatabase.ImportAsset(assetPath);
		Selection.activeObject = AssetDatabase.LoadAssetAtPath<Object>(assetPath);
	}
	
	// Due to bizarre decision by Unity to not expose this method, we have to access it via Reflection
	private static string GetEditorFocusDirectory()
	{
		var _tryGetActiveFolderPath = typeof(ProjectWindowUtil).GetMethod( "TryGetActiveFolderPath", BindingFlags.Static | BindingFlags.NonPublic );

		object[] args = new object[] { null };
		bool found = (bool)_tryGetActiveFolderPath.Invoke( null, args );
		if(!found) {
			Debug.LogError("Could not get Editor Focus Path");
			return "";
		}
		return (string)args[0];
	}
}

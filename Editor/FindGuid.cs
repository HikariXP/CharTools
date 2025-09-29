/*
 * Author: CharSui
 * Created On: 2024.03.15
 * Description: 传入Guid选择对应的资源
 */

#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

public class FindGuid : EditorWindow
{
	// 目标文件的GUID
	public string targetGUID;

	[MenuItem("CharTools/FindGuid")]
	public static void OnShow()
	{
		GetWindow<FindGuid>();
	}

	private void OnGUI()
	{
		targetGUID = EditorGUILayout.TextField(targetGUID);

		if (GUILayout.Button("Find it"))
		{
			SelectFile();
		}
	}

	private void SelectFile()
	{
		// 直接通过GUID获取文件路径
		var path = AssetDatabase.GUIDToAssetPath(targetGUID);
		if (!string.IsNullOrEmpty(path))
		{
			// 选中目标文件
			Selection.activeObject = AssetDatabase.LoadAssetAtPath<Object>(path);
		}
	}
}

#endif
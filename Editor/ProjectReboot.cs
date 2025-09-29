/*
 * Author: CharSui
 * Created On: 2025.09.29
 * Description: 项目原地重启，对于有时候Unity的内存占用比较高，或者有些插件需要重启才能生效的情况
 * 并且绑定了Alt+R的快捷键
 */

using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
public class ProjectReboot
{
	[MenuItem("CharTools/Reboot &r", false, 1)]
	private static void ExcuteReopenProject()
	{
		EditorApplication.OpenProject(Application.dataPath.Replace("Assets", string.Empty));
	}
}
#endif
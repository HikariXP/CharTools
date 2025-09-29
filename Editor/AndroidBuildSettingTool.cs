using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

#if UNITY_ANDROID && UNITY_EDITOR

public class AndroidBuildSettingTool : EditorWindow
{

    private string selectedAndroidSDKFolderPath;

    private string selectedGradleFolderPath;

    private bool isInited = false;

    //一般而言这三个地址是由Unity指定的，固定不变的
    private static string baseProjectTemplatePath = @"Assets\Plugins\Android\baseProjectTemplate.gradle";
    private static string launcherTemplatePath = @"Assets\Plugins\Android\launcherTemplate.gradle";
    private static string mainTemplatePath = @"Assets\Plugins\Android\mainTemplate.gradle";

    private GUILayoutOption[] BtnBrowseLayoutOption = new GUILayoutOption[] { GUILayout.MaxWidth(160), GUILayout.MinWidth(80) };

    [MenuItem("CharSuiMDTool/AndroidBuildSettingTool")]
    static void OpenWindow()
    {
        var window = GetWindow<AndroidBuildSettingTool>(false, "AndroidBuildSettingTool");
        window.Show();
    }

    private void OnGUI()
    {
        OnDrawGradleSetting();

        OnDrawAndroidSDKPath();

        OnDrawGradleTemplateSetting();
    }

    private void OnDrawGradleSetting()
    {
        GUILayout.Label("Gradle Setting");

        GUILayout.BeginHorizontal();

        EditorGUILayout.TextField("Gradle Folder:", EditorPrefs.GetString(PreferenceKeys.gradlePath));

        if (GUILayout.Button("Browse", BtnBrowseLayoutOption))
        {
            selectedGradleFolderPath = EditorUtility.OpenFolderPanel("Select Folder", "", "");

            if (!string.IsNullOrWhiteSpace(selectedGradleFolderPath))
            {
                // 将选定的文件夹路径保存到Unity的Preferences设置面板中的Gradle目标路径
                EditorPrefs.SetString(PreferenceKeys.gradlePath, selectedGradleFolderPath);
            }
        }


        GUILayout.EndHorizontal();
    }

    private void OnDrawAndroidSDKPath()
    {

        GUILayout.Label("AndroidSDK Setting");

        GUILayout.BeginHorizontal();

        EditorGUILayout.TextField("AndroidSDK Folder:", EditorPrefs.GetString(PreferenceKeys.androidSdkPath));

        if (GUILayout.Button("Browse", BtnBrowseLayoutOption))
        {
            selectedGradleFolderPath = EditorUtility.OpenFolderPanel("Select Folder", "C:\\Users\\peropero\\AppData\\Local\\Android\\Sdk", "");

            if (!string.IsNullOrWhiteSpace(selectedAndroidSDKFolderPath))
            {
                // 将选定的文件夹路径保存到Unity的Preferences设置面板中的Gradle目标路径
                EditorPrefs.SetString(PreferenceKeys.gradlePath, selectedAndroidSDKFolderPath);
            }
        }

        GUILayout.EndHorizontal();
    }


    private void OnDrawGradleTemplateSetting()
    {
        OnDrawAGPSetting();
        OnDrawBuildToolVersionSetting();
        OnDrawBundleVersionCodeSetting();
    }

    /// <summary>
    /// 修改APG版本
    /// </summary>
    private void OnDrawAGPSetting()
    {
        GUILayout.Label("GradleTemplate Setting");

        if (File.Exists(baseProjectTemplatePath))
        {
            var APGVersionInput = EditorGUILayout.DelayedTextField("APGVersion", GetCurrentAGPVersion());

            if (APGVersionInput.Equals(GetCurrentAGPVersion())) return;

            if (string.IsNullOrEmpty(APGVersionInput))
            {
                return;
            }

            if (ValidateAGPVersionString(APGVersionInput))
            {
                string fileContent = File.ReadAllText(baseProjectTemplatePath);

                string dectededVersion = GetCurrentAGPVersion();

                string replacedContent = Regex.Replace(fileContent, $"classpath 'com.android.tools.build:gradle:{dectededVersion}'", $"classpath 'com.android.tools.build:gradle:{APGVersionInput}'");

                //不清楚为什么这样是失效的。可能是替换上没能成功替换
                //fileContent.Replace(dectededVersion, inputNewVersion);

                File.WriteAllText(baseProjectTemplatePath, replacedContent, Encoding.UTF8);

                Debug.Log("已修改AGP版本号为" + APGVersionInput);
            }
            else
            {
                Debug.LogError(APGVersionInput + "非法AGP版本号，应该符合X.X.X");
            }
        }
        else
        {
            GUILayout.Label("[Warning] Can't Find baseProjectTemplatePath");
        }
    }

    /// <summary>
    /// 修改模板中指定的buildToolVersion
    /// </summary>
    private void OnDrawBuildToolVersionSetting()
    {
        if (File.Exists(launcherTemplatePath))
        {
            var buildToolVersionInput = EditorGUILayout.DelayedTextField("BuildToolVersion", GetCurrentBuildToolVersion());

            if (string.IsNullOrEmpty(buildToolVersionInput)) return;

            if (buildToolVersionInput.Equals(GetCurrentBuildToolVersion())) return;



            if (ValidateBuildToolVersionString(buildToolVersionInput))
            {
                string fileContent = File.ReadAllText(launcherTemplatePath);

                string dectededVersion = GetCurrentBuildToolVersion();

                string replacedContent = Regex.Replace(fileContent, $"buildToolsVersion '{dectededVersion}'", $"buildToolsVersion '{buildToolVersionInput}'");

                //不清楚为什么这样是失效的。可能是替换上没能成功替换
                //fileContent.Replace(dectededVersion, inputNewVersion);

                File.WriteAllText(launcherTemplatePath, replacedContent, Encoding.UTF8);

                Debug.Log("已修改BuildTool版本号为" + buildToolVersionInput);
            }
            else
            {
                Debug.LogError(buildToolVersionInput + "非法BuildTool版本号，应该符合X.X.X.X");
            }
        }
        else
        {
            GUILayout.Label("[Warning] Can't Find launcherTemplatePath");
        }
    }

    private void OnDrawBundleVersionCodeSetting()
    {
        var inputNewVersion = EditorGUILayout.DelayedIntField("BundleVersion:", PlayerSettings.Android.bundleVersionCode);

        if (PlayerSettings.Android.bundleVersionCode.Equals(inputNewVersion)) return;

        PlayerSettings.Android.bundleVersionCode = inputNewVersion;

        Debug.Log("已修改BundleVersion为:" + PlayerSettings.Android.bundleVersionCode);
    }

    private string GetCurrentAGPVersion()
    {
        string fileContent = File.ReadAllText(baseProjectTemplatePath);
        string pattern = @"com.android.tools.build:gradle:(\d+\.\d+\.\d+)"; // 正则表达式模式

        Match match = Regex.Match(fileContent, pattern);

        if (match.Success)
        {
            return match.Groups[1].Value;
        }
        else
        {
            return string.Empty;
        }
    }

    private string GetCurrentBuildToolVersion()
    {
        string lanucherContent = File.ReadAllText(launcherTemplatePath);
        //string mainContent = File.ReadAllText(mainTemplatePath);
        string pattern = @"buildToolsVersion '(\d+(?:\.\d+)+)'"; // 正则表达式模式

        Match launcherMatch = Regex.Match(lanucherContent, pattern);
        //Match mainMatch = Regex.Match(mainContent, pattern);

        if (launcherMatch.Success)
        {
            return launcherMatch.Groups[1].Value;
        }
        else
        {
            return string.Empty;
        }
    }



    private bool ValidateAGPVersionString(string versionCodeInput)
    {
        string pattern = @"^\d+\.\d+\.\d+$";
        return Regex.IsMatch(versionCodeInput, pattern);
    }

    private bool ValidateBuildToolVersionString(string versionCodeInput)
    {
        string pattern = @"^\d+\.\d+\.\d+$";
        return Regex.IsMatch(versionCodeInput, pattern);
    }

    protected struct PreferenceKeys
    {
        internal const string gradlePath = "GradlePath";

        internal const string androidSdkPath = "AndroidSdkRoot";
    }
}

#endif
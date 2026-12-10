using System;
using UnityEditor;
using UnityEngine;

namespace Harukoto.MaterialSwitcher.RepositoryInstaller
{
    internal sealed class RepositoryInstallerWindow : EditorWindow
    {
        private const string RepositoryUrl =
            "https://raw.githubusercontent.com/Harukoto-Project/material-switcher/vpm/index.json";

        [InitializeOnLoadMethod]
        private static void ShowOnFirstImport()
        {
            if (Application.isBatchMode)
                return;

            string key = "com.harukoto.material-switcher.repository-installer:" + Application.dataPath;
            if (EditorPrefs.GetBool(key))
                return;

            EditorApplication.delayCall += () =>
            {
                EditorPrefs.SetBool(key, true);
                Open();
            };
        }

        [MenuItem("Harukoto Project/Add Material Switcher Repository")]
        private static void Open()
        {
            var window = GetWindow<RepositoryInstallerWindow>("Material Switcher Repository");
            window.minSize = new Vector2(390, 105);
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("VPM Repository", EditorStyles.boldLabel);
            EditorGUILayout.SelectableLabel(RepositoryUrl, EditorStyles.textField, GUILayout.Height(EditorGUIUtility.singleLineHeight));
            using var buttons = new EditorGUILayout.HorizontalScope();
            if (GUILayout.Button("Add to VCC"))
                AddRepository("vcc");
            if (GUILayout.Button("Add to ALCOM"))
                AddRepository("alcom");
            if (GUILayout.Button("Copy URL"))
                EditorGUIUtility.systemCopyBuffer = RepositoryUrl;
        }

        private static void AddRepository(string scheme)
        {
            Application.OpenURL($"{scheme}://vpm/addRepo?url={Uri.EscapeDataString(RepositoryUrl)}");
        }
    }
}

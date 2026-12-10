using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Harukoto.MaterialPreviewer
{
    internal sealed class MaterialPreviewerWindow : EditorWindow
    {
        private const string MenuPath = "Tools/Material Switcher";

        [SerializeField] private GameObject target;
        [SerializeField] private DefaultAsset folder;
        [SerializeField] private Renderer rendererTarget;
        [SerializeField] private int slot;

        private Renderer[] renderers = Array.Empty<Renderer>();
        private GUIContent[] rendererLabels = Array.Empty<GUIContent>();
        private Material[] candidates = Array.Empty<Material>();
        private GUIContent[] candidateLabels = Array.Empty<GUIContent>();
        private bool refreshRenderers = true;
        private bool refreshCandidates = true;
        private Vector2 scrollPosition;
        private int language;

        [MenuItem(MenuPath)]
        private static void Open()
        {
            var window = GetWindow<MaterialPreviewerWindow>("Material Switcher");
            window.minSize = new Vector2(315, 230);
            if (!window.target)
                window.SetTarget(Selection.activeGameObject);
        }

        private void OnEnable()
        {
            language = MaterialSwitcherText.Language;
            Undo.undoRedoPerformed += Repaint;
        }
        private void OnDisable() => Undo.undoRedoPerformed -= Repaint;

        private void OnHierarchyChange()
        {
            refreshRenderers = true;
            Repaint();
        }

        private void OnProjectChange()
        {
            refreshCandidates = true;
            Repaint();
        }

        private void OnSelectionChange() => Repaint();

        private void OnGUI()
        {
            using var scroll = new EditorGUILayout.ScrollViewScope(scrollPosition);
            scrollPosition = scroll.scrollPosition;

            int nextLanguage = EditorGUILayout.Popup("Language", language, MaterialSwitcherText.Languages);
            if (nextLanguage != language)
            {
                language = nextLanguage;
                MaterialSwitcherText.Language = language;
            }

            DrawInputs();
            if (refreshRenderers)
                LoadRenderers();
            if (refreshCandidates)
                LoadCandidates();

            if (!target)
            {
                EditorGUILayout.HelpBox(T(Message.SelectTarget), MessageType.Info);
                return;
            }

            if (renderers.Length == 0)
            {
                EditorGUILayout.HelpBox(T(Message.NoRenderers), MessageType.Info);
                return;
            }

            int rendererIndex = Array.IndexOf(renderers, rendererTarget);
            int nextRendererIndex = EditorGUILayout.Popup(new GUIContent("Renderer"), rendererIndex, rendererLabels);
            if (nextRendererIndex != rendererIndex)
            {
                rendererTarget = renderers[nextRendererIndex];
                slot = 0;
            }

            if (!rendererTarget)
                return;

            Material[] materials = rendererTarget.sharedMaterials;
            if (materials.Length == 0)
            {
                EditorGUILayout.HelpBox(T(Message.NoSlots), MessageType.Info);
                return;
            }

            slot = Mathf.Clamp(slot, 0, materials.Length - 1);
            DrawSlots(materials);
            DrawSwitcher(materials[slot]);
        }

        private void DrawInputs()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                var nextTarget = (GameObject)EditorGUILayout.ObjectField(T(Message.Target), target, typeof(GameObject), true);
                if (nextTarget != target && (!nextTarget || IsSceneObject(nextTarget)))
                    SetTarget(nextTarget);

                var selection = Selection.activeGameObject;
                using (new EditorGUI.DisabledScope(!IsSceneObject(selection) || selection == target))
                {
                    if (GUILayout.Button(T(Message.UseSelection), GUILayout.ExpandWidth(false)))
                        SetTarget(selection);
                }
            }

            var nextFolder = (DefaultAsset)EditorGUILayout.ObjectField(T(Message.Folder), folder, typeof(DefaultAsset), false);
            if (nextFolder != folder && (!nextFolder || AssetDatabase.IsValidFolder(AssetDatabase.GetAssetPath(nextFolder))))
            {
                folder = nextFolder;
                refreshCandidates = true;
            }
            EditorGUILayout.Space();
        }

        private void SetTarget(GameObject value)
        {
            target = IsSceneObject(value) ? value : null;
            rendererTarget = null;
            slot = 0;
            refreshRenderers = true;
        }

        private static bool IsSceneObject(GameObject value) => value && !EditorUtility.IsPersistent(value);

        private void LoadRenderers()
        {
            refreshRenderers = false;
            renderers = target
                ? target.GetComponentsInChildren<Renderer>(true)
                    .Where(item => item is MeshRenderer || item is SkinnedMeshRenderer)
                    .ToArray()
                : Array.Empty<Renderer>();
            var root = target ? target.transform : null;
            rendererLabels = renderers.Select(item =>
            {
                string path = AnimationUtility.CalculateTransformPath(item.transform, root);
                return new GUIContent(string.IsNullOrEmpty(path) ? target.name : path);
            }).ToArray();

            if (Array.IndexOf(renderers, rendererTarget) < 0)
            {
                rendererTarget = renderers.FirstOrDefault();
                slot = 0;
            }
        }

        private void LoadCandidates()
        {
            refreshCandidates = false;
            candidates = Array.Empty<Material>();
            candidateLabels = Array.Empty<GUIContent>();

            string folderPath = AssetDatabase.GetAssetPath(folder);
            if (!AssetDatabase.IsValidFolder(folderPath))
                return;

            string[] paths = AssetDatabase.FindAssets("t:Material", new[] { folderPath })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => string.Equals(Path.GetExtension(path), ".mat", StringComparison.OrdinalIgnoreCase))
                .OrderBy(Path.GetFileNameWithoutExtension, StringComparer.OrdinalIgnoreCase)
                .ThenBy(path => path, StringComparer.Ordinal)
                .ToArray();

            candidates = paths.Select(AssetDatabase.LoadAssetAtPath<Material>).Where(material => material).ToArray();
            candidateLabels = candidates.Select(material =>
            {
                string path = AssetDatabase.GetAssetPath(material);
                string relativePath = path.Substring(folderPath.Length + 1);
                return new GUIContent(relativePath.Substring(0, relativePath.Length - ".mat".Length).Replace("/", " › "), path);
            }).ToArray();
        }

        private void DrawSlots(Material[] materials)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField(T(Message.Slots), EditorStyles.boldLabel);
            using var slots = new EditorGUILayout.VerticalScope(EditorStyles.helpBox);
            for (int index = 0; index < materials.Length; index++)
            {
                using var row = new EditorGUILayout.HorizontalScope();
                if (GUILayout.Toggle(slot == index, T(Message.Slot, index + 1), EditorStyles.miniButton, GUILayout.Width(85)))
                    slot = index;

                Material material = materials[index];
                var label = new GUIContent(material ? material.name : T(Message.EmptySlot), AssetDatabase.GetAssetPath(material));
                EditorGUILayout.LabelField(label);
            }
        }

        private void DrawSwitcher(Material current)
        {
            EditorGUILayout.Space();
            if (!folder || candidates.Length == 0)
            {
                string message = folder ? T(Message.EmptyFolder) : T(Message.ChooseFolder);
                EditorGUILayout.HelpBox(message, MessageType.Info);
                return;
            }

            int currentIndex = Array.IndexOf(candidates, current);
            EditorGUILayout.LabelField(T(Message.SwitchSlot, slot + 1), currentIndex < 0
                ? T(Message.CandidateCount, candidates.Length)
                : $"{currentIndex + 1} / {candidates.Length}");

            using var row = new EditorGUILayout.HorizontalScope();
            using var disabled = new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode);
            int nextIndex = currentIndex;
            if (GUILayout.Button(new GUIContent("←", T(Message.Previous)), EditorStyles.miniButtonLeft, GUILayout.Width(30)))
                nextIndex = currentIndex <= 0 ? candidates.Length - 1 : currentIndex - 1;
            if (GUILayout.Button(new GUIContent("→", T(Message.Next)), EditorStyles.miniButtonRight, GUILayout.Width(30)))
                nextIndex = (currentIndex + 1) % candidates.Length;

            Rect popup = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight);
            int picked = currentIndex;
            if (currentIndex < 0)
            {
                // An unlisted material still needs a visible dropdown with no selected candidate.
                GUIContent[] options = new[] { new GUIContent(T(Message.ChooseMaterial)) }.Concat(candidateLabels).ToArray();
                picked = EditorGUI.Popup(popup, 0, options) - 1;
            }
            else
            {
                picked = EditorGUI.Popup(popup, currentIndex, candidateLabels);
            }
            if (picked != currentIndex)
                nextIndex = picked;

            if (nextIndex >= 0 && nextIndex != currentIndex)
                ReplaceMaterial(rendererTarget, slot, candidates[nextIndex]);
        }

        private string T(Message message) => MaterialSwitcherText.Get(language, message);
        private string T(Message message, int value) => string.Format(T(message), value);

        private static void ReplaceMaterial(Renderer renderer, int slotIndex, Material material)
        {
            var materials = renderer.sharedMaterials;
            Undo.RecordObject(renderer, "Switch Material");
            materials[slotIndex] = material;
            renderer.sharedMaterials = materials;
            PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            SceneView.RepaintAll();
        }
    }
}

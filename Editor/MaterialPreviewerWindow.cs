using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Harukoto.MaterialPreviewer
{
    internal sealed class MaterialPreviewerWindow : EditorWindow
    {
        private const string MenuPath = "Harukoto Project/Material Switcher";

        [SerializeField] private GameObject target;
        [SerializeField] private DefaultAsset folder;
        [SerializeField] private Renderer rendererTarget;
        [SerializeField] private int slot;

        private Renderer[] renderers = Array.Empty<Renderer>();
        private MaterialGroup[] groups = Array.Empty<MaterialGroup>();
        private readonly Dictionary<int, HashSet<(Renderer Renderer, int Index)>> selectedSlots =
            new Dictionary<int, HashSet<(Renderer Renderer, int Index)>>();
        private MaterialGroup pickerGroup;
        private (Renderer Renderer, int Index)[] pickerSlots;
        private Material[] candidates = Array.Empty<Material>();
        private GUIContent[] candidateLabels = Array.Empty<GUIContent>();
        private bool refreshRenderers = true;
        private bool refreshCandidates = true;
        private bool selectFirstGroup = true;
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
        private void OnFocus() => Repaint();

        private void OnGUI()
        {
            if (HandleMaterialPicker())
                return;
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

            if (Event.current.type == EventType.Layout)
            {
                groups = MaterialGroup.Collect(renderers);
                if (groups.Length > 0 && (selectFirstGroup || rendererTarget) &&
                    !groups.Any(group => group.Slots.Contains((rendererTarget, slot))))
                    (rendererTarget, slot) = groups[0].Slots[0];
                selectFirstGroup = false;
            }
            if (groups.Length == 0)
            {
                EditorGUILayout.HelpBox(T(Message.NoSlots), MessageType.Info);
                return;
            }

            DrawGroups();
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
            selectFirstGroup = true;
            selectedSlots.Clear();
            pickerGroup = null;
            pickerSlots = null;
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

        private void DrawGroups()
        {
            MaterialGroup active = groups.FirstOrDefault(group => group.Slots.Contains((rendererTarget, slot)));
            bool editable = !EditorApplication.isPlayingOrWillChangePlaymode;
            EditorGUILayout.Space();
            EditorGUILayout.LabelField(T(Message.Slots), EditorStyles.boldLabel);
            foreach (MaterialGroup group in groups)
            {
                bool expanded = group == active;
                selectedSlots.TryGetValue(group.Key, out var selection);
                using var panel = new EditorGUILayout.VerticalScope(EditorStyles.helpBox);
                using (new EditorGUILayout.HorizontalScope())
                {
                    Rect foldout = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight, GUILayout.Width(14));
                    if (EditorGUI.Foldout(foldout, expanded, GUIContent.none) != expanded)
                    {
                        (rendererTarget, slot) = expanded ? (null, 0) : group.Slots[0];
                        GUIUtility.ExitGUI();
                    }

                    Material current = group.Material;
                    var label = new GUIContent(current ? current.name : T(Message.EmptySlot), T(Message.ChooseMaterial));
                    Rect field = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight);
                    using var disabled = new EditorGUI.DisabledScope(!editable || !group.Slots.Any(entry => IsSelected(selection, entry)));
                    if (EditorGUI.DropdownButton(field, label, FocusType.Keyboard))
                    {
                        pickerGroup = group;
                        pickerSlots = group.Slots.Where(entry => IsSelected(selection, entry)).ToArray();
                        EditorGUIUtility.ShowObjectPicker<Material>(current, false, string.Empty, GetInstanceID());
                    }
                }

                if (expanded)
                    DrawGroupContents(group, selection, editable);
            }
        }

        private void DrawGroupContents(MaterialGroup group, HashSet<(Renderer Renderer, int Index)> selection, bool editable)
        {
            EditorGUILayout.LabelField("Renderer", EditorStyles.miniBoldLabel);
            foreach (var entries in group.Slots.Where(entry => entry.Renderer).GroupBy(entry => entry.Renderer))
            {
                string path = AnimationUtility.CalculateTransformPath(entries.Key.transform, target.transform);
                string indices = string.Join(", ", entries.Select(entry => (entry.Index + 1).ToString()));
                var label = new GUIContent($"{(path.Length > 0 ? path : target.name)}  ({indices})");
                bool any = entries.Any(entry => IsSelected(selection, entry));
                bool all = entries.All(entry => IsSelected(selection, entry));
                bool previousMixed = EditorGUI.showMixedValue;
                EditorGUI.showMixedValue = any && !all;
                EditorGUI.BeginChangeCheck();
                bool include = EditorGUILayout.ToggleLeft(label, all);
                bool changed = EditorGUI.EndChangeCheck();
                EditorGUI.showMixedValue = previousMixed;
                if (!changed)
                    continue;
                if (selection == null)
                {
                    selection = group.Slots.ToHashSet();
                    selectedSlots[group.Key] = selection;
                }
                if (include)
                    selection.UnionWith(entries);
                else
                    selection.ExceptWith(entries);
            }

            DrawSwitcher(group, selection, editable);
        }

        private static bool IsSelected(HashSet<(Renderer Renderer, int Index)> selection, (Renderer Renderer, int Index) entry)
            => selection == null || selection.Contains(entry);

        private void DrawSwitcher(MaterialGroup group, HashSet<(Renderer Renderer, int Index)> selection, bool editable)
        {
            EditorGUILayout.Space();
            if (!folder || candidates.Length == 0)
            {
                string message = folder ? T(Message.EmptyFolder) : T(Message.ChooseFolder);
                EditorGUILayout.HelpBox(message, MessageType.Info);
                return;
            }

            int currentIndex = Array.IndexOf(candidates, group.Material);
            EditorGUILayout.LabelField(T(Message.SwitchGroup), currentIndex < 0
                ? string.Format(T(Message.CandidateCount), candidates.Length)
                : $"{currentIndex + 1} / {candidates.Length}");

            using var row = new EditorGUILayout.HorizontalScope();
            using var disabled = new EditorGUI.DisabledScope(!editable || !group.Slots.Any(entry => IsSelected(selection, entry)));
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
                ApplyMaterial(group, group.Slots.Where(entry => IsSelected(selection, entry)), candidates[nextIndex]);
        }

        private bool HandleMaterialPicker()
        {
            Event evt = Event.current;
            if (pickerGroup == null || evt.type != EventType.ExecuteCommand ||
                (evt.commandName != "ObjectSelectorClosed" && evt.commandName != "ObjectSelectorCanceled") ||
                EditorGUIUtility.GetObjectPickerControlID() != GetInstanceID())
                return false;

            MaterialGroup group = pickerGroup;
            var slots = pickerSlots;
            pickerGroup = null;
            pickerSlots = null;
            if (evt.commandName == "ObjectSelectorClosed" && !EditorApplication.isPlayingOrWillChangePlaymode)
                ApplyMaterial(group, slots, EditorGUIUtility.GetObjectPickerObject() as Material);
            evt.Use();
            return true;
        }

        private void ApplyMaterial(MaterialGroup group, IEnumerable<(Renderer Renderer, int Index)> slots, Material material)
        {
            var updated = MaterialGroup.Replace(slots, group.Material, material);
            if (updated.Length == 0)
                return;

            // Keep the checked slots active if their new material joins another group.
            selectedSlots[material ? material.GetInstanceID() : 0] = updated.ToHashSet();
            (rendererTarget, slot) = updated[0];
            Repaint();
        }

        private string T(Message message) => MaterialSwitcherText.Get(language, message);
    }
}

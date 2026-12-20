using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace Xiomi403.FolderSetup
{
    public sealed class FolderSetupWindow : EditorWindow
    {
        const string MenuPath = "Tools/FolderSetup";
        static readonly string[] LanguageLabels = { "日本語", "English" };

        [SerializeField] List<string> folders = new List<string>();
        [SerializeField] bool useGameFolder = true;

        SetupState state;
        List<string> missing = new List<string>();
        ReorderableList list;
        Vector2 scroll;
        GUIStyle missingStyle;

        [MenuItem(MenuPath)]
        static void Open()
        {
            var window = GetWindow<FolderSetupWindow>();
            window.titleContent = new GUIContent("FolderSetup");
            window.minSize = new Vector2(360f, 420f);
            window.Show();
        }

        void OnEnable()
        {
            if (folders.Count == 0)
                folders.AddRange(DefaultFolders.Paths);

            list = new ReorderableList(folders, typeof(string), true, true, true, true)
            {
                drawHeaderCallback = rect => EditorGUI.LabelField(rect, Loc.Get("FolderList")),
                drawElementCallback = DrawElement,
                elementHeight = EditorGUIUtility.singleLineHeight + 4f,
                onAddCallback = l =>
                {
                    folders.Add(string.Empty);
                    l.index = folders.Count - 1;
                },
            };

            RefreshState();
        }

        void OnFocus() => RefreshState();

        void OnProjectChange()
        {
            RefreshState();
            Repaint();
        }

        void RefreshState()
        {
            state = FolderSetupUtility.Detect();
            missing = state.IsSetUp
                ? FolderSetupUtility.FindMissing(FolderSetupUtility.GetRoot(state.UsesGameFolder), DefaultFolders.Paths)
                : new List<string>();
        }

        void DrawElement(Rect rect, int index, bool isActive, bool isFocused)
        {
            rect.y += 2f;
            rect.height = EditorGUIUtility.singleLineHeight;
            folders[index] = EditorGUI.TextField(rect, folders[index]);
        }

        void OnGUI()
        {
            if (missingStyle == null)
            {
                missingStyle = new GUIStyle(EditorStyles.boldLabel);
                missingStyle.normal.textColor = new Color(0.95f, 0.45f, 0.35f);
            }

            DrawLanguageBar();
            EditorGUILayout.Space(4f);

            scroll = EditorGUILayout.BeginScrollView(scroll);
            if (state.IsSetUp)
                DrawLockedView();
            else
                DrawSetupView();
            EditorGUILayout.EndScrollView();
        }

        void DrawLanguageBar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.FlexibleSpace();
                int selected = GUILayout.Toolbar((int)Loc.Current, LanguageLabels, EditorStyles.toolbarButton, GUILayout.Width(140f));
                if (selected != (int)Loc.Current)
                    Loc.Current = (UILanguage)selected;
            }
        }

        // ---- 初回：編集可能な画面 ----
        void DrawSetupView()
        {
            EditorGUILayout.LabelField(Loc.Get("HeaderSetup"), EditorStyles.boldLabel);

            useGameFolder = EditorGUILayout.ToggleLeft(Loc.Get("UseGame"), useGameFolder);
            EditorGUILayout.LabelField(Loc.Get("UseGameHint"), EditorStyles.miniLabel);
            EditorGUILayout.LabelField(Loc.Format("Destination", FolderSetupUtility.GetRoot(useGameFolder)), EditorStyles.miniLabel);
            EditorGUILayout.Space(4f);

            list.DoLayoutList();

            if (GUILayout.Button(Loc.Get("ResetDefaults")))
            {
                folders.Clear();
                folders.AddRange(DefaultFolders.Paths);
                GUI.FocusControl(null);
            }

            var validation = Validate();
            foreach (var message in validation.Errors)
                EditorGUILayout.HelpBox(message, MessageType.Error);
            foreach (var message in validation.Warnings)
                EditorGUILayout.HelpBox(message, MessageType.Warning);

            EditorGUILayout.Space(8f);
            using (new EditorGUI.DisabledScope(validation.Errors.Count > 0 || validation.Paths.Count == 0))
            {
                if (GUILayout.Button(Loc.Get("Create"), GUILayout.Height(30f)))
                    Run(FolderSetupUtility.GetRoot(useGameFolder), validation.Paths);
            }
        }

        // ---- 2回目以降：グレーアウト＋欠落補完のみ ----
        void DrawLockedView()
        {
            var root = FolderSetupUtility.GetRoot(state.UsesGameFolder);

            EditorGUILayout.LabelField(Loc.Get("HeaderComplete"), EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(Loc.Get("LockedInfo"), MessageType.Info);

            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.ToggleLeft(Loc.Get("UseGame"), state.UsesGameFolder);
                EditorGUILayout.LabelField(Loc.Format("Destination", root), EditorStyles.miniLabel);
            }
            EditorGUILayout.Space(4f);

            foreach (var path in DefaultFolders.Paths)
            {
                bool exists = !missing.Contains(path);
                using (new EditorGUILayout.HorizontalScope())
                {
                    using (new EditorGUI.DisabledScope(true))
                        EditorGUILayout.TextField(path);

                    GUILayout.Label(
                        Loc.Get(exists ? "StatusOk" : "StatusMissing"),
                        exists ? EditorStyles.miniLabel : missingStyle,
                        GUILayout.Width(60f));
                }
            }

            EditorGUILayout.Space(8f);
            if (missing.Count == 0)
                EditorGUILayout.HelpBox(Loc.Get("AllPresent"), MessageType.None);

            using (new EditorGUI.DisabledScope(missing.Count == 0))
            {
                if (GUILayout.Button(Loc.Format("Complete", missing.Count), GUILayout.Height(30f)))
                    Run(root, new List<string>(missing));
            }
        }

        void Run(string root, IReadOnlyList<string> paths)
        {
            var result = FolderSetupUtility.CreateFolders(root, paths);

            foreach (var conflict in result.Conflicts)
                Debug.LogWarning("[FolderSetup] " + Loc.Format("Conflict", conflict));

            var message = result.Created.Count > 0
                ? Loc.Format("Done", result.Created.Count)
                : Loc.Get("NothingCreated");
            Debug.Log("[FolderSetup] " + message);
            ShowNotification(new GUIContent(message));

            RefreshState();
            GUIUtility.ExitGUI();
        }

        sealed class Validation
        {
            public readonly List<string> Paths = new List<string>();
            public readonly List<string> Errors = new List<string>();
            public readonly List<string> Warnings = new List<string>();
        }

        Validation Validate()
        {
            var validation = new Validation();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < folders.Count; i++)
            {
                int line = i + 1;
                var issue = FolderSetupUtility.Normalize(folders[i], out var normalized, out var detail);

                switch (issue)
                {
                    case PathIssue.Empty:
                        break; // 空行は無視
                    case PathIssue.EmptySegment:
                        validation.Errors.Add(Loc.Format("ErrEmptySegment", line));
                        break;
                    case PathIssue.DotSegment:
                        validation.Errors.Add(Loc.Format("ErrDotSegment", line));
                        break;
                    case PathIssue.InvalidChar:
                        validation.Errors.Add(Loc.Format("ErrInvalidChar", line, detail));
                        break;
                    case PathIssue.HiddenName:
                        validation.Errors.Add(Loc.Format("ErrHiddenName", line, detail));
                        break;
                    default:
                        if (seen.Add(normalized))
                            validation.Paths.Add(normalized);
                        else
                            validation.Warnings.Add(Loc.Format("WarnDuplicate", line, normalized));
                        break;
                }
            }

            return validation;
        }
    }
}

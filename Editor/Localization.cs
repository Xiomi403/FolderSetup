using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Xiomi403.FolderSetup
{
    internal enum UILanguage
    {
        Japanese = 0,
        English = 1,
    }

    /// <summary>
    /// ウィンドウ表示の日本語／英語切り替え。
    /// Japanese / English UI text.
    /// </summary>
    internal static class Loc
    {
        const string PrefKey = "Xiomi403.FolderSetup.Language";

        static UILanguage? current;

        public static UILanguage Current
        {
            get
            {
                if (!current.HasValue)
                {
                    var fallback = Application.systemLanguage == SystemLanguage.Japanese
                        ? UILanguage.Japanese
                        : UILanguage.English;
                    current = (UILanguage)EditorPrefs.GetInt(PrefKey, (int)fallback);
                }
                return current.Value;
            }
            set
            {
                current = value;
                EditorPrefs.SetInt(PrefKey, (int)value);
            }
        }

        // { key, { 日本語, English } }
        static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
        {
            { "HeaderSetup", new[] { "初期設定", "Initial Setup" } },
            { "HeaderComplete", new[] { "欠落フォルダの補完", "Restore Missing Folders" } },
            { "UseGame", new[] { "Gameフォルダ内に作成する", "Create inside the Game folder" } },
            { "UseGameHint", new[] { "オフの場合は Assets 直下に作成します。", "When off, folders are created directly under Assets." } },
            { "Destination", new[] { "作成先: {0}", "Destination: {0}" } },
            { "FolderList", new[] { "作成するフォルダ（「/」区切りで子フォルダ）", "Folders to create (use \"/\" for subfolders)" } },
            { "ResetDefaults", new[] { "初期値に戻す", "Reset to Defaults" } },
            { "Create", new[] { "フォルダ作成", "Create Folders" } },
            { "LockedInfo", new[]
                {
                    "初期設定は完了しています。初期一覧のうち不足しているフォルダのみ作成できます。既存のフォルダやファイルには一切変更を加えません。",
                    "Initial setup is complete. Only missing default folders can be created. Existing folders and files are never modified.",
                }
            },
            { "StatusOk", new[] { "あり", "OK" } },
            { "StatusMissing", new[] { "不足", "Missing" } },
            { "Complete", new[] { "不足フォルダを補完（{0}件）", "Create Missing Folders ({0})" } },
            { "AllPresent", new[] { "初期フォルダはすべて揃っています。", "All default folders are present." } },
            { "Done", new[] { "{0} 個のフォルダを作成しました。", "Created {0} folder(s)." } },
            { "NothingCreated", new[] { "作成が必要なフォルダはありませんでした。", "No folders needed to be created." } },
            { "Conflict", new[] { "同名のファイルが存在するため作成できませんでした: {0}", "Skipped because a file with the same name exists: {0}" } },
            { "ErrEmptySegment", new[] { "{0}行目: 「/」が連続しています。", "Line {0}: consecutive \"/\"." } },
            { "ErrDotSegment", new[] { "{0}行目: 「.」「..」はフォルダ名に使えません。", "Line {0}: \".\" and \"..\" cannot be used as folder names." } },
            { "ErrInvalidChar", new[] { "{0}行目: 使えない文字が含まれています（{1}）。", "Line {0}: contains an invalid character ({1})." } },
            { "ErrHiddenName", new[]
                {
                    "{0}行目: 「{1}」は「.」で始まる、または「.」「~」で終わるため Unity に無視されます。",
                    "Line {0}: \"{1}\" starts with \".\" or ends with \".\" / \"~\", so Unity would ignore it.",
                }
            },
            { "WarnDuplicate", new[] { "{0}行目: 「{1}」は重複しているため無視します。", "Line {0}: \"{1}\" is a duplicate and will be ignored." } },
        };

        public static string Get(string key) =>
            Table.TryGetValue(key, out var texts) ? texts[(int)Current] : key;

        public static string Format(string key, params object[] args) =>
            string.Format(Get(key), args);
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Xiomi403.FolderSetup
{
    internal readonly struct SetupState
    {
        public readonly bool IsSetUp;
        public readonly bool UsesGameFolder;

        public SetupState(bool isSetUp, bool usesGameFolder)
        {
            IsSetUp = isSetUp;
            UsesGameFolder = usesGameFolder;
        }
    }

    internal enum PathIssue
    {
        None,
        Empty,
        EmptySegment,
        DotSegment,
        InvalidChar,
        HiddenName,
    }

    internal sealed class CreateResult
    {
        public readonly List<string> Created = new List<string>();
        public readonly List<string> Conflicts = new List<string>();
    }

    internal static class FolderSetupUtility
    {
        public const string AssetsRoot = "Assets";
        public const string GameRoot = "Assets/Game";
        const string KeepFileName = ".gitkeep";

        // Windows で使えない文字（macOS/Linux でも共有時の事故を防ぐため一律で禁止）
        static readonly char[] InvalidChars = { '<', '>', ':', '"', '|', '?', '*' };

        static string ProjectRoot => Path.GetDirectoryName(Application.dataPath);

        public static string GetRoot(bool useGameFolder) => useGameFolder ? GameRoot : AssetsRoot;

        static string ToFullPath(string assetPath) =>
            Path.Combine(ProjectRoot, assetPath.Replace('/', Path.DirectorySeparatorChar));

        public static bool FolderExists(string assetPath) => Directory.Exists(ToFullPath(assetPath));

        /// <summary>
        /// 設定を保存しないため、フォルダの有無から初期設定済みかを判定する。
        /// 1. Assets/Game があれば「Game内に作成済み」
        /// 2. 初期一覧の最上位フォルダの半数以上が Assets 直下にあれば「Assets直下に作成済み」
        ///    （Unity 6 のテンプレートが作る Assets/Scenes だけでは判定されないようにするため）
        /// </summary>
        public static SetupState Detect()
        {
            if (FolderExists(GameRoot))
                return new SetupState(true, true);

            var topLevel = DefaultFolders.TopLevel;
            int found = topLevel.Count(name => FolderExists(AssetsRoot + "/" + name));
            if (topLevel.Count > 0 && found * 2 >= topLevel.Count)
                return new SetupState(true, false);

            return new SetupState(false, true);
        }

        public static List<string> FindMissing(string root, IEnumerable<string> relativePaths) =>
            relativePaths.Where(rel => !FolderExists(root + "/" + rel)).ToList();

        /// <summary>
        /// 入力されたパスを整形・検証する。「\」は「/」に、前後の空白と「/」は除去。
        /// </summary>
        public static PathIssue Normalize(string raw, out string normalized, out string detail)
        {
            normalized = null;
            detail = null;

            var text = (raw ?? string.Empty).Trim().Replace('\\', '/').Trim('/');
            if (text.Length == 0)
                return PathIssue.Empty;

            var segments = text.Split('/');
            for (int i = 0; i < segments.Length; i++)
            {
                var segment = segments[i].Trim();

                if (segment.Length == 0)
                    return PathIssue.EmptySegment;

                if (segment == "." || segment == "..")
                    return PathIssue.DotSegment;

                foreach (var c in segment)
                {
                    if (c < 32)
                    {
                        detail = "0x" + ((int)c).ToString("X2");
                        return PathIssue.InvalidChar;
                    }
                    if (Array.IndexOf(InvalidChars, c) >= 0)
                    {
                        detail = c.ToString();
                        return PathIssue.InvalidChar;
                    }
                }

                if (segment.StartsWith(".") || segment.EndsWith(".") || segment.EndsWith("~"))
                {
                    detail = segment;
                    return PathIssue.HiddenName;
                }

                segments[i] = segment;
            }

            normalized = string.Join("/", segments);
            return PathIssue.None;
        }

        /// <summary>
        /// 存在しないフォルダだけを作成する。既存のフォルダ・ファイルには触れない。
        /// 新しく作った空フォルダには .gitkeep を置き、Git でも構成が残るようにする。
        /// </summary>
        public static CreateResult CreateFolders(string root, IEnumerable<string> relativePaths)
        {
            var result = new CreateResult();

            // 親 → 子の順に並べた作成候補（親フォルダも自動で含める）
            var ordered = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            void Add(string assetPath)
            {
                if (seen.Add(assetPath))
                    ordered.Add(assetPath);
            }

            if (root != AssetsRoot)
                Add(root);

            foreach (var rel in relativePaths)
            {
                var current = root;
                foreach (var segment in rel.Split('/'))
                {
                    current += "/" + segment;
                    Add(current);
                }
            }

            var blocked = new List<string>();
            foreach (var assetPath in ordered)
            {
                if (blocked.Any(b => assetPath.StartsWith(b + "/", StringComparison.OrdinalIgnoreCase)))
                    continue;

                var fullPath = ToFullPath(assetPath);
                if (Directory.Exists(fullPath))
                    continue;

                if (File.Exists(fullPath))
                {
                    result.Conflicts.Add(assetPath);
                    blocked.Add(assetPath);
                    continue;
                }

                Directory.CreateDirectory(fullPath);
                result.Created.Add(assetPath);
            }

            // 子フォルダを持たない（＝空の）新規フォルダにだけ .gitkeep を置く
            foreach (var assetPath in result.Created)
            {
                var fullPath = ToFullPath(assetPath);
                if (!Directory.EnumerateFileSystemEntries(fullPath).Any())
                    File.WriteAllText(Path.Combine(fullPath, KeepFileName), string.Empty);
            }

            if (result.Created.Count > 0)
                AssetDatabase.Refresh();

            return result;
        }
    }
}

# FolderSetup

Unity プロジェクト作成直後のフォルダ作成を一括で行うエディタ拡張です。
An editor extension that creates a standard folder structure right after a Unity project is created.

## 動作環境 / Requirements

- Unity 6 (6000.0) 以降 / or later

## インストール / Installation

1. Window > Package Manager を開く / Open Window > Package Manager
2. 左上の「+」→「Install package from git URL...」
3. 次の URL を入力 / Enter the URL:

```
https://github.com/Xiomi403/FolderSetup.git
```

## 使い方 / Usage

Tools > FolderSetup でウィンドウを開きます。 / Open the window from Tools > FolderSetup.

### 初回 / First run

- 「Gameフォルダ内に作成する」がオン（初期値）の場合は `Assets/Game/` 以下に、オフの場合は `Assets/` 直下に作成します。
  When "Create inside the Game folder" is on (default), folders are created under `Assets/Game/`; when off, directly under `Assets/`.
- 一覧は自由に追加・削除・並べ替えできます。`Audio/BGM` のように「/」で子フォルダを指定します。
  Add, remove or reorder entries freely. Use `/` for subfolders, e.g. `Audio/BGM`.
- 一覧の編集内容は保存されません。 / Edits to the list are not saved.

### 2回目以降 / Later runs

- 初期設定済みと判定された場合、入力欄はグレーアウトされ、初期一覧のうち不足しているフォルダだけを補完できます。
  Once setup is detected, the inputs are locked and only missing default folders can be restored.
- 既存のフォルダやファイルには一切変更を加えません。 / Existing folders and files are never modified.

### 判定方法 / Detection

- `Assets/Game` がある → Game 内に作成済み / `Assets/Game` exists → set up inside Game
- 初期一覧の最上位フォルダの半数以上が `Assets/` 直下にある → Assets 直下に作成済み
  At least half of the default top-level folders exist under `Assets/` → set up under Assets

### .gitkeep

Git は空フォルダを記録しないため、新しく作成した空フォルダには `.gitkeep` を置きます。
Unity は「.」で始まるファイルを読み込まないため、Project ウィンドウには表示されません。不要になったら削除して構いません。

Git does not track empty folders, so a `.gitkeep` is placed in each newly created empty folder.
Unity ignores files starting with `.`, so it does not appear in the Project window. Feel free to delete it later.

## 表示言語 / Language

ウィンドウ右上で日本語 / English を切り替えられます（選択は EditorPrefs に保存）。
Switch between Japanese and English at the top right of the window (stored in EditorPrefs).

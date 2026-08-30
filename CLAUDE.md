# TestRepository — Unity 共同開発プロジェクト

Unity **6000.5.1f1** / URP。GitHub: `cutzkey/TestRepository`。

## 開発フロー

- `main` は常にビルド可能な状態を保つ。作業は必ずブランチを切って PR にする（`feature/xxx`, `fix/xxx`）。
- PR は最低1人のレビューを経てマージ。
- 直接 `main` に push しない。

## Unity 固有のルール（重要）

- **`.meta` ファイルは必ずコミットする**。追加・移動・削除した資産の `.meta` を含め忘れると参照が壊れる。
- **シーン / プレハブは同時に1人だけ編集する**。`.unity` / `.prefab` はマージが困難。
  大きなシーンは Prefab や Additive Scene に分割し、担当を分ける。編集前に Slack 等で宣言する。
- `ProjectSettings/` の変更は PR 説明に明記してレビューする。
- バイナリ資産（画像・音声・FBX・フォント等）は **Git LFS 管理**（`.gitattributes` で設定済み）。
  新種の拡張子を追加したら `.gitattributes` を更新する。
- シリアライズは Force Text（設定済み・変更しない）。

## コード

- C# スクリプトは `Assets/Scripts/` 配下。
- 命名: クラス/メソッドは PascalCase、ローカル変数/引数は camelCase、private フィールドは `_camelCase`。
- `MonoBehaviour` の肥大化を避け、ロジックは単体テスト可能なクラスに分離する。

## Claude Code の使い方

- C# のロジック実装・リファクタ・差分レビュー（`/code-review`）に活用する。
- `.unity` / `.prefab` の YAML 差分は Claude では読みにくい。配置・アート調整は Unity エディタで確認する。
- Library/, Temp/, Logs/, UserSettings/ は `.gitignore` 済み。触らない。

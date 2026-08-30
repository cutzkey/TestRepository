# Jump Item Game（ステージ1）

## コンセプト

**アイテムを入手するとジャンプできる。ジャンプすると消費される。接地すると再生成される。**

- プレイヤー（猫）は最初ジャンプできない。
- ジェム型アイテムに触れると「ジャンプストック」を補充する。
  - 緑 = 1（単発ジャンプ）
  - 金 = 2（**二段ジャンプ**が可能に）
  - 空色 = 3（三段まで）
- ジャンプ1回で 1 消費。地上でも空中でも跳べる（空中で跳ぶ = 二段ジャンプ）。
- **接地した瞬間**、空になっているスポナーがアイテムを再生成する。
- 接地でストックは減らない（アイテムを取り直す必要はない）。ミス時のみリセット。

## ジャンプ感（`PlayerController2D`）

- コヨーテタイム / ジャンプ先行入力（バッファ）
- 可変ジャンプ高（ボタンを離すと即失速 `lowJumpMult`）
- 頂点でふわっと（`apexGravityMult` + 横移動ちょいブースト `apexHangBonus`）
- 速い落下（`fallGravityMult`）＋落下速度上限
- スクワッシュ&ストレッチ、着地の砂ぼこり・カメラ揺れ
- 空中ジャンプは軽いバク宙演出付き

## 猫プレイヤー（`CatAnimator`）

アート素材なしの手続きアニメーション。ドット絵パーツを組み上げ、
脚の運び・尻尾の揺れ・耳・瞬き・スクワッシュを毎フレーム計算。
状態: Idle / Run / Jump / Fall。

## UI（`PixelHud` / `PixelFont` / `PixelUI`）

テラリア風のドット絵 UI。5x7 ビットマップフォント（英数字）＋
ベベル付き木枠パネル。IMGUI 実装で Canvas 不要。

## 遊び方

1. Unity でプロジェクトを開く（初回はパッケージ取得で待つ）。
2. `Assets/Scenes/Stage1.unity` を開く（Build Settings 登録済み）。
   無ければ **Tools ▸ Jump Item Game ▸ Build Stage 1 Scene**。
3. **Play**。ステージ・猫・カメラ・HUD・背景はすべて実行時生成。

### 操作

| 操作 | キー |
|---|---|
| 移動 | A / D または ←/→ |
| ジャンプ | Space / ↑ / W（ストック消費。空中で二段） |
| リスタート | R |

## ステージ構成（`Stage1Layout.cs` の数値だけで調整可）

左から右へ 7 セクション：

1. **A 導入** — 平地で「拾う→跳ぶ」
2. **B ギャップ** — 奈落越え＋チェックポイント
3. **C 上り階段** — 単発ジャンプを連続で
4. **D 二段ジャンプ登場** — 横に広い（8m）ギャップ。金アイテムで越える
5. **E 二段で高く** — 高低差 4m超の足場を登る
6. **F 棘の谷** — 浮き足場を空中ジャンプで渡る（落ちると棘）
7. **G 降りてゴール** — 3 段降りて旗へ

チェックポイント 5 箇所。

## スクリプト

| ファイル | 役割 |
|---|---|
| `JumpCharge.cs` | ジャンプストック（中心の状態） |
| `PlayerController2D.cs` | 移動・接地判定・ジャンプ感・二段ジャンプ |
| `CatAnimator.cs` | 猫の手続きアニメーション |
| `JumpItem.cs` / `ItemSpawner.cs` | アイテムと再生成（tier 1〜3） |
| `GameManager.cs` | 進行・接地→再生成・チェックポイント・クリア |
| `Hazard/Checkpoint/Goal.cs` | 棘 / 中間地点 / ゴール |
| `CameraFollow.cs` | 追従＋カメラ揺れ |
| `PixelArt.cs` | ドット絵スプライトを実行時に焼く |
| `PixelFont.cs` / `PixelUI.cs` / `PixelHud.cs` | テラリア風 UI |
| `PuffEffect.cs` | 砂ぼこり |
| `ParallaxLayer.cs` | 背景パララックス |
| `PrimitiveFactory.cs` | ブロック・アイテム生成 |
| `Stage1Layout.cs` | ステージ数値 |
| `StageBuilder.cs` | 全体の組み立て。R で `Rebuild()` |
| `Editor/JumpItemGameMenu.cs` | シーン生成メニュー |
| `Editor/PlayModeSmokeTest.cs` | バッチ実行の簡易スモークテスト |

## チューニングの勘所

- ジャンプ：`PlayerController2D` の `jumpVelocity` `airJumpVelocity`
  `gravityScale` `fallGravityMult` `lowJumpMult` `apexGravityMult`
- アイテム再生成の間：`ItemSpawner.respawnDelay`
- ステージ形状・アイテム種別・落下死ライン：`Stage1Layout.cs`

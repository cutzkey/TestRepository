# Jump Item Game（ステージ1）

## コンセプト

**アイテムを入手するとジャンプできる。ジャンプすると消費される。接地すると再生成される。**

- プレイヤーは最初ジャンプできない。
- 光る玉（JumpItem）に触れると「ジャンプ権」を1つ得る（`JumpCharge`）。
- ジャンプで権利を消費（空中では跳べない ＝ 実質1段ジャンプ）。
- **接地した瞬間**、空になっているスポナーがアイテムを再生成する（`respawnDelay` 秒後）。
- つまり「アイテムを拾う → 跳ぶ → 着地 → また拾う」を繰り返して進む。

## 遊び方

1. Unity でプロジェクトを開く（初回はパッケージ取得でしばらく待つ）。
2. メニュー **Tools ▸ Jump Item Game ▸ Build Stage 1 Scene** を実行。
   `Assets/Scenes/Stage1.unity` が生成され、Build Settings にも登録される。
3. **Play** を押す。ステージ・プレイヤー・カメラ・HUD はすべて実行時に組み上がる
   （アート素材・プレハブ不要）。

既存シーンで試したい場合は **Tools ▸ Jump Item Game ▸ Add Builder To Active Scene**
で `StageBuilder` を1個置くだけでも動く。

### 操作

| 操作 | キー |
|---|---|
| 移動 | A / D または ←/→ |
| ジャンプ | Space / ↑ / W（アイテム所持時のみ） |
| リスタート | R |

## ステージ構成（`Stage1Layout.cs` の数値だけで調整可）

左から右へ 6 セクション：

1. **A 導入** — 平地で「拾う→跳ぶ」を覚える
2. **B 最初のギャップ** — 奈落越え＋チェックポイント
3. **C 上り階段** — 段ごとにアイテムを拾って登る
4. **D 棘越え** — 横 4.0 の思い切ったジャンプ
5. **E 浮き足場 + 奈落** — 小さい足場を連続で。落ちると棘
6. **F 最後の上り** — 3 段登ってゴール旗へ

チェックポイントは 4 箇所。ミスすると直近のチェックポイントへ戻り、
アイテムとジャンプ権はリセットされる。

## スクリプト構成

| ファイル | 役割 |
|---|---|
| `GameInput.cs` | 新 Input System の薄いラッパー（キーボード/パッド直接ポーリング） |
| `JumpCharge.cs` | ジャンプ権を1つ保持する状態（中心） |
| `PlayerController2D.cs` | 横移動・接地判定・ジャンプ（権利＋接地時のみ）・落下死 |
| `JumpItem.cs` | 拾うと `JumpCharge.Grant()`。既に所持なら消えない |
| `ItemSpawner.cs` | 定位置にアイテム生成。接地通知で空なら再生成 |
| `GameManager.cs` | 進行管理。接地→再生成、チェックポイント、ミス、クリア |
| `Hazard.cs` / `Checkpoint.cs` / `Goal.cs` | 棘 / 中間地点 / ゴール（すべてトリガー） |
| `CameraFollow.cs` | プレイヤー追従（進行方向を先読み） |
| `SimpleHud.cs` | IMGUI の最小 HUD（Canvas 不要） |
| `PrimitiveFactory.cs` | 実行時にスプライト/ブロックを生成 |
| `Stage1Layout.cs` | ステージ1のレイアウト数値 |
| `StageBuilder.cs` | 上記を組み立てるブートストラップ。R で `Rebuild()` |
| `Editor/JumpItemGameMenu.cs` | シーン生成メニュー |

## チューニングの勘所

- ジャンプの高さ/距離：`PlayerController2D` の `jumpVelocity` `gravityScale`
  `fallGravityMultiplier` `moveSpeed`
- アイテム再生成の間：`ItemSpawner.respawnDelay`
- 落下死ライン：`Stage1Layout` の `killY`

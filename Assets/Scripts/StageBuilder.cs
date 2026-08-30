using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// シーンに1つ置くだけ。Awake でステージ・プレイヤー・カメラ・HUD を実行時生成する。
    /// アート素材やプレハブ不要 = プロジェクトを開いて Play するだけで遊べる。
    /// リスタート(R)は Rebuild() で丸ごと組み直す（ビルド設定への登録に依存しない）。
    /// </summary>
    public class StageBuilder : MonoBehaviour
    {
        public static StageBuilder Instance { get; private set; }

        [Header("色")]
        public Color groundColor = new Color(0.36f, 0.42f, 0.34f);
        public Color groundEdgeColor = new Color(0.52f, 0.60f, 0.40f);
        public Color hazardColor = new Color(0.80f, 0.24f, 0.24f);
        public Color playerColor = new Color(0.30f, 0.60f, 1f);
        public Color checkpointColor = new Color(0.95f, 0.85f, 0.30f);
        public Color goalColor = new Color(0.30f, 0.95f, 0.45f);
        public Color backgroundColor = new Color(0.09f, 0.10f, 0.14f);

        GameObject _stageRoot;
        GameObject _managerRoot;

        void Awake()
        {
            Instance = this;
            Rebuild();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Rebuild()
        {
            if (_stageRoot != null)
            {
                _stageRoot.SetActive(false); // 旧オブジェクトの Update を即停止
                Destroy(_stageRoot);
            }

            var level = Stage1Layout.Build();

            _stageRoot = new GameObject("Stage");
            var root = _stageRoot.transform;

            // GameManager は作り直さず使い回す（シングルトンの二重生成を避ける）
            if (_managerRoot == null)
            {
                _managerRoot = new GameObject("GameManager");
                _managerRoot.AddComponent<GameManager>();
                _managerRoot.AddComponent<SimpleHud>();
            }
            var gm = _managerRoot.GetComponent<GameManager>();
            gm.ResetForRebuild();
            gm.KillY = level.killY;

            BuildGround(level, root);
            BuildHazards(level, root);
            BuildSpawners(level, root);
            BuildCheckpoints(level, root);
            BuildGoal(level, root);

            var player = BuildPlayer(level.playerStart, root);
            gm.RegisterPlayer(player, level.playerStart);

            SetupCamera(player.transform);
        }

        void BuildGround(LevelData level, Transform root)
        {
            var parent = new GameObject("Ground").transform;
            parent.SetParent(root, false);
            int i = 0;
            foreach (var r in level.ground)
            {
                PrimitiveFactory.CreateBlock($"Slab_{i}", r, groundColor, parent, solid: true);
                // 上面のふち（見やすさ用の装飾、当たり判定なし）
                var edge = new Rect(r.xMin, r.yMax - 0.14f, r.width, 0.14f);
                PrimitiveFactory.CreateBlock($"Edge_{i}", edge, groundEdgeColor, parent, solid: false, sortingOrder: 1);
                i++;
            }
        }

        void BuildHazards(LevelData level, Transform root)
        {
            var parent = new GameObject("Hazards").transform;
            parent.SetParent(root, false);
            int i = 0;
            foreach (var r in level.hazards)
            {
                var block = PrimitiveFactory.CreateBlock($"Hazard_{i}", r, hazardColor, parent, solid: false, trigger: true);
                block.AddComponent<Hazard>();

                int spikes = Mathf.Max(2, Mathf.RoundToInt(r.width / 0.6f));
                for (int k = 0; k < spikes; k++)
                {
                    var t = new GameObject("Spike");
                    t.transform.SetParent(block.transform, false);
                    float localX = -0.5f + (k + 0.5f) / spikes;
                    t.transform.localPosition = new Vector3(localX, 0.5f, 0f);
                    t.transform.localScale = new Vector3(0.9f / block.transform.localScale.x, 1.1f / block.transform.localScale.y, 1f);
                    var sr = t.AddComponent<SpriteRenderer>();
                    sr.sprite = PrimitiveFactory.Triangle;
                    sr.sharedMaterial = PrimitiveFactory.SpriteMaterial;
                    sr.color = new Color(0.95f, 0.5f, 0.5f);
                    sr.sortingOrder = 2;
                }
                i++;
            }
        }

        void BuildSpawners(LevelData level, Transform root)
        {
            var parent = new GameObject("ItemSpawners").transform;
            parent.SetParent(root, false);
            int i = 0;
            foreach (var pos in level.itemSpawners)
            {
                var go = new GameObject($"Spawner_{i}");
                go.transform.SetParent(parent, false);
                go.transform.position = pos;
                go.AddComponent<ItemSpawner>();
                i++;
            }
        }

        /// <summary>スケールなしの GameObject + トリガー BoxCollider2D。見た目は子スプライトで付ける。</summary>
        static GameObject CreateTriggerVolume(string name, Vector2 center, Vector2 size, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = size;
            return go;
        }

        static void AddSpriteChild(Transform parent, Vector2 localPos, Vector2 localSize, Color color, int order)
        {
            var s = new GameObject("Visual");
            s.transform.SetParent(parent, false);
            s.transform.localPosition = localPos;
            s.transform.localScale = new Vector3(localSize.x, localSize.y, 1f);
            var sr = s.AddComponent<SpriteRenderer>();
            sr.sprite = PrimitiveFactory.Square;
            sr.sharedMaterial = PrimitiveFactory.SpriteMaterial;
            sr.color = color;
            sr.sortingOrder = order;
        }

        void BuildCheckpoints(LevelData level, Transform root)
        {
            var parent = new GameObject("Checkpoints").transform;
            parent.SetParent(root, false);
            int i = 0;
            foreach (var pos in level.checkpoints)
            {
                var go = CreateTriggerVolume($"Checkpoint_{i}", pos + new Vector2(0f, 1.4f), new Vector2(1.6f, 3.6f), parent);
                AddSpriteChild(go.transform, new Vector2(0f, 0.1f), new Vector2(0.18f, 3.0f), checkpointColor, 1);
                AddSpriteChild(go.transform, new Vector2(0.35f, 1.0f), new Vector2(0.8f, 0.6f), checkpointColor, 1);
                go.AddComponent<Checkpoint>().respawnOffset = new Vector2(0f, -0.3f);
                i++;
            }
        }

        void BuildGoal(LevelData level, Transform root)
        {
            var go = CreateTriggerVolume("Goal", level.goal + new Vector2(0f, -0.4f), new Vector2(2.2f, 4.6f), root);
            AddSpriteChild(go.transform, new Vector2(-0.6f, 0f), new Vector2(0.24f, 4.4f), new Color(0.9f, 0.9f, 0.9f), 1);
            AddSpriteChild(go.transform, new Vector2(0.1f, 1.7f), new Vector2(1.5f, 1.1f), goalColor, 2);
            go.AddComponent<Goal>();
        }

        PlayerController2D BuildPlayer(Vector2 start, Transform root)
        {
            var go = new GameObject("Player");
            go.transform.SetParent(root, false);
            go.transform.position = start;

            var body = new GameObject("Sprite");
            body.transform.SetParent(go.transform, false);
            body.transform.localScale = new Vector3(0.8f, 1.1f, 1f);
            var sr = body.AddComponent<SpriteRenderer>();
            sr.sprite = PrimitiveFactory.Square;
            sr.sharedMaterial = PrimitiveFactory.SpriteMaterial;
            sr.color = playerColor;
            sr.sortingOrder = 10;

            var rb = go.AddComponent<Rigidbody2D>();
            rb.freezeRotation = true;

            var col = go.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(0.78f, 1.08f);
            col.direction = CapsuleDirection2D.Vertical;

            go.AddComponent<JumpCharge>();
            var pc = go.AddComponent<PlayerController2D>();
            pc.groundMask = 1 << PrimitiveFactory.GroundLayer;

            return pc;
        }

        void SetupCamera(Transform target)
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 6.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = backgroundColor;
            cam.transform.position = new Vector3(target.position.x, target.position.y + 1.5f, -10f);

            var follow = cam.GetComponent<CameraFollow>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
            follow.target = target;
        }
    }
}

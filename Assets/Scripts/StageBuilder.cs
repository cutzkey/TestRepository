using UnityEngine;
using UnityEngine.Rendering;

namespace JumpItemGame
{
    /// <summary>
    /// シーンに1つ置くだけ。Awake でステージ・プレイヤー・カメラ・HUD を実行時生成する。
    /// アート素材やプレハブ不要 = プロジェクトを開いて Play するだけで遊べる。
    /// リスタート(R)は Rebuild() で丸ごと組み直す。
    /// </summary>
    public class StageBuilder : MonoBehaviour
    {
        public static StageBuilder Instance { get; private set; }

        [Header("色（テラリア風）")]
        public Color dirtColor = new Color(0.42f, 0.28f, 0.18f);
        public Color grassColor = new Color(0.36f, 0.62f, 0.30f);
        public Color hazardColor = new Color(0.72f, 0.20f, 0.22f);
        public Color checkpointColor = new Color(0.98f, 0.86f, 0.32f);
        public Color goalColor = new Color(0.35f, 0.95f, 0.5f);
        public Color backgroundColor = new Color(0.10f, 0.11f, 0.17f);

        GameObject _stageRoot;
        GameObject _managerRoot;
        int _stage = 1;

        void Awake()
        {
            Instance = this;
            Rebuild();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void LoadStage(int n)
        {
            _stage = Mathf.Clamp(n, 1, LevelCatalog.Count);
            Rebuild();
        }

        public void Rebuild()
        {
            if (_stageRoot != null)
            {
                _stageRoot.SetActive(false);
                Destroy(_stageRoot);
            }

            var level = LevelCatalog.Build(_stage);

            _stageRoot = new GameObject("Stage");
            var root = _stageRoot.transform;

            if (_managerRoot == null)
            {
                _managerRoot = new GameObject("GameManager");
                _managerRoot.AddComponent<GameManager>();
                _managerRoot.AddComponent<PixelHud>();
            }
            var gm = _managerRoot.GetComponent<GameManager>();
            gm.ResetForRebuild();
            gm.SetStage(_stage, LevelCatalog.Count);
            gm.KillY = level.killY;

            var player = BuildPlayer(level.playerStart, root);
            SetupCamera(player);

            BuildBackground(root);
            BuildGround(level, root);
            BuildHazards(level, root);
            BuildSpawners(level, root);
            BuildCheckpoints(level, root);
            BuildGoal(level, root);

            gm.RegisterPlayer(player, level.playerStart);
        }

        // ---------------- 背景（パララックス） ----------------

        void BuildBackground(Transform root)
        {
            var cam = Camera.main != null ? Camera.main.transform : null;
            AddParallaxLayer(root, cam, 0.25f, -60, new Color(0.14f, 0.15f, 0.24f), 7f, 10f);
            AddParallaxLayer(root, cam, 0.5f, -40, new Color(0.17f, 0.16f, 0.26f), 4f, 6f);
        }

        void AddParallaxLayer(Transform root, Transform cam, float factor, int order, Color color, float minH, float maxH)
        {
            var go = new GameObject($"BG_{factor}");
            go.transform.SetParent(root, false);
            var pl = go.AddComponent<ParallaxLayer>();
            pl.cam = cam;
            pl.factor = factor;

            var rng = new System.Random(order);
            for (int i = 0; i < 26; i++)
            {
                float x = i * 12f - 20f;
                float hgt = Mathf.Lerp(minH, maxH, (float)rng.NextDouble());
                float w = Mathf.Lerp(8f, 16f, (float)rng.NextDouble());
                var b = new GameObject("hill");
                b.transform.SetParent(go.transform, false);
                b.transform.localPosition = new Vector3(x, hgt / 2f - 2f, 0f);
                b.transform.localScale = new Vector3(w, hgt, 1f);
                var sr = b.AddComponent<SpriteRenderer>();
                sr.sprite = PixelArt.RoundRect(48, 48, 14, (Color32)color, 48);
                sr.sharedMaterial = PixelArt.Mat;
                sr.color = color;
                sr.sortingOrder = order;
            }
        }

        // ---------------- 地形 ----------------

        void BuildGround(LevelData level, Transform root)
        {
            var parent = new GameObject("Ground").transform;
            parent.SetParent(root, false);
            int i = 0;
            foreach (var r in level.ground)
            {
                PrimitiveFactory.CreateBlock($"Slab_{i}", r, dirtColor, parent, solid: true);
                var grass = new Rect(r.xMin, r.yMax - 0.28f, r.width, 0.28f);
                PrimitiveFactory.CreateBlock($"Grass_{i}", grass, grassColor, parent, solid: false, sortingOrder: 1);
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

                int spikes = Mathf.Clamp(Mathf.RoundToInt(r.width / 0.55f), 2, 64);
                for (int k = 0; k < spikes; k++)
                {
                    var t = new GameObject("Spike");
                    t.transform.SetParent(block.transform, false);
                    float localX = -0.5f + (k + 0.5f) / spikes;
                    t.transform.localPosition = new Vector3(localX, 0.55f, 0f);
                    t.transform.localScale = new Vector3(1.0f / block.transform.localScale.x, 1.3f / block.transform.localScale.y, 1f);
                    var sr = t.AddComponent<SpriteRenderer>();
                    sr.sprite = PrimitiveFactory.Triangle;
                    sr.sharedMaterial = PrimitiveFactory.SpriteMaterial;
                    sr.color = new Color(0.85f, 0.85f, 0.9f);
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
            foreach (var def in level.itemSpawners)
            {
                var go = new GameObject($"Spawner_{i}");
                go.transform.SetParent(parent, false);
                go.transform.position = def.pos;
                go.AddComponent<ItemSpawner>().amount = def.amount;
                i++;
            }
        }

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

            var sg = go.AddComponent<SortingGroup>();
            sg.sortingOrder = 30;

            var catGO = new GameObject("Cat");
            catGO.transform.SetParent(go.transform, false);
            catGO.transform.localPosition = new Vector3(0f, -0.06f, 0f);
            catGO.AddComponent<CatAnimator>();

            var rb = go.AddComponent<Rigidbody2D>();
            rb.freezeRotation = true;

            var col = go.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(0.72f, 1.05f);
            col.direction = CapsuleDirection2D.Vertical;

            go.AddComponent<JumpCharge>();
            var pc = go.AddComponent<PlayerController2D>();
            pc.groundMask = 1 << PrimitiveFactory.GroundLayer;

            return pc;
        }

        void SetupCamera(PlayerController2D player)
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var cgo = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = cgo.AddComponent<Camera>();
                cgo.AddComponent<AudioListener>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 6.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = backgroundColor;
            cam.transform.position = new Vector3(player.transform.position.x, player.transform.position.y + 1.6f, -10f);

            var follow = cam.GetComponent<CameraFollow>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
            follow.target = player.transform;
            follow.player = player;
            follow.Snap();
        }
    }
}

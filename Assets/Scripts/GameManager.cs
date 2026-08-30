using System.Collections.Generic;
using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// ステージ進行の管理。中心ルール：
    ///   ・アイテム入手 → ジャンプストック補充
    ///   ・ジャンプ → 1 消費（地上/空中）
    ///   ・接地 → 空のスポナーがアイテム再生成
    /// クリア時、次ステージがあれば SPACE で移行。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public float KillY = -10f;

        readonly List<ItemSpawner> _spawners = new();
        PlayerController2D _player;
        JumpCharge _playerCharge;

        public Vector2 RespawnPoint { get; private set; }
        public int Deaths { get; private set; }
        public bool Won { get; private set; }
        public bool InputLocked => Won;

        public int Stage { get; private set; } = 1;
        public int StageCount { get; private set; } = 1;
        public bool HasNextStage => Stage < StageCount;

        public JumpCharge PlayerCharge => _playerCharge;

        float _wonAt;

        void Awake() => Instance = this;
        void OnDestroy() { if (Instance == this) Instance = null; }

        void Update()
        {
            if (StageBuilder.Instance == null) return;

            if (Won)
            {
                if (Time.time - _wonAt > 0.6f && GameInput.JumpPressed)
                    StageBuilder.Instance.LoadStage(HasNextStage ? Stage + 1 : 1);
                return;
            }

            if (GameInput.RestartPressed)
                StageBuilder.Instance.LoadStage(Stage);
        }

        // ---- ライフサイクル ----

        public void SetStage(int stage, int count)
        {
            Stage = stage;
            StageCount = count;
        }

        public void ResetForRebuild()
        {
            _spawners.Clear();
            _player = null;
            _playerCharge = null;
            Deaths = 0;
            Won = false;
        }

        public void RegisterPlayer(PlayerController2D player, Vector2 start)
        {
            _player = player;
            _playerCharge = player.GetComponent<JumpCharge>();
            RespawnPoint = start;
        }

        public void RegisterSpawner(ItemSpawner spawner)
        {
            if (!_spawners.Contains(spawner)) _spawners.Add(spawner);
        }

        // ---- ルール ----

        public void NotifyPlayerLanded()
        {
            for (int i = 0; i < _spawners.Count; i++)
                if (_spawners[i] != null) _spawners[i].Refill();
        }

        public void SetCheckpoint(Vector2 point) => RespawnPoint = point;

        public void KillPlayer()
        {
            if (_player == null || Won) return;

            Deaths++;
            _player.transform.position = RespawnPoint;
            _player.ResetMotion();
            if (_playerCharge != null) _playerCharge.Clear();

            for (int i = 0; i < _spawners.Count; i++)
                if (_spawners[i] != null) _spawners[i].SpawnNow();
        }

        public void Win()
        {
            if (Won) return;
            Won = true;
            _wonAt = Time.time;
            if (_player != null) _player.ResetMotion();
        }
    }
}

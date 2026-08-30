using System.Collections.Generic;
using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// ステージ全体の進行管理。中心ルール：
    ///   ・アイテム入手 → ジャンプ可能
    ///   ・ジャンプ → 権利を消費
    ///   ・接地 → 空のスポナーがアイテムを再生成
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

        public JumpCharge PlayerCharge => _playerCharge;

        void Awake()
        {
            Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            if (GameInput.RestartPressed && StageBuilder.Instance != null)
                StageBuilder.Instance.Rebuild();
        }

        // ---- ライフサイクル ----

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

        /// <summary>プレイヤーが接地した瞬間に呼ばれる。空スポナーを再生成予約。</summary>
        public void NotifyPlayerLanded()
        {
            for (int i = 0; i < _spawners.Count; i++)
                if (_spawners[i] != null) _spawners[i].Refill();
        }

        public void SetCheckpoint(Vector2 point)
        {
            RespawnPoint = point;
        }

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
            Won = true;
            if (_player != null) _player.ResetMotion();
        }
    }
}

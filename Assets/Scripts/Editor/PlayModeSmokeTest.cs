using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JumpItemGame.EditorTools
{
    /// <summary>
    /// バッチモードで数秒プレイして例外が出ないか確認する簡易スモークテスト。
    ///   Unity -batchmode -projectPath . -executeMethod JumpItemGame.EditorTools.PlayModeSmokeTest.Run
    /// ドメインリロードを無効化して静的コールバックを生かす。
    /// </summary>
    public static class PlayModeSmokeTest
    {
        static int _errors;
        static double _enterAt;
        static bool _poked;
        static bool _stage2;
        static bool _finishing;

        static bool _savedOptEnabled;
        static EnterPlayModeOptions _savedOpt;

        public static void Run()
        {
            _savedOptEnabled = EditorSettings.enterPlayModeOptionsEnabled;
            _savedOpt = EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload | EnterPlayModeOptions.DisableSceneReload;

            EditorSceneManager.OpenScene("Assets/Scenes/Stage1.unity");

            // UI 系の遅延生成を先に叩く
            PixelFont.Warm();
            PixelUI.Warm();

            Application.logMessageReceived += OnLog;
            EditorApplication.playModeStateChanged += OnStateChanged;
            EditorApplication.update += OnUpdate;
            _errors = 0;
            _poked = false;
            _stage2 = false;
            _finishing = false;
            _enterAt = EditorApplication.timeSinceStartup;
            EditorApplication.isPlaying = true;
        }

        static void OnLog(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            {
                _errors++;
                Debug.Log($"[SmokeTest] captured {type}: {condition}\n{stackTrace}");
            }
        }

        static void OnUpdate()
        {
            double t = EditorApplication.timeSinceStartup - _enterAt;

            if (EditorApplication.isPlaying && !_poked && t > 2.0)
            {
                _poked = true;
                var charge = Object.FindAnyObjectByType<JumpCharge>();
                var rb = Object.FindAnyObjectByType<Rigidbody2D>();
                if (charge != null) charge.Grant(3);
                if (rb != null) rb.linearVelocity = new Vector2(4f, 14f);
                Debug.Log($"[SmokeTest] poked player (charge={(charge != null)}, rb={(rb != null)})");
            }

            // ステージ2 の構築も通す
            if (EditorApplication.isPlaying && _poked && !_stage2 && t > 3.5)
            {
                _stage2 = true;
                if (StageBuilder.Instance != null) StageBuilder.Instance.LoadStage(2);
                Debug.Log("[SmokeTest] loaded stage 2");
            }

            if (!_finishing && t > 6.5)
            {
                _finishing = true;
                if (EditorApplication.isPlaying) EditorApplication.isPlaying = false;
                else Finish();
            }

            if (t > 25.0) { Debug.Log("[SmokeTest] hard timeout"); Finish(); }
        }

        static void OnStateChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredPlayMode)
                Debug.Log("[SmokeTest] entered play mode");
            else if (change == PlayModeStateChange.EnteredEditMode)
                Finish();
        }

        static void Finish()
        {
            EditorApplication.update -= OnUpdate;
            EditorApplication.playModeStateChanged -= OnStateChanged;
            Application.logMessageReceived -= OnLog;
            EditorSettings.enterPlayModeOptionsEnabled = _savedOptEnabled;
            EditorSettings.enterPlayModeOptions = _savedOpt;
            Debug.Log($"[SmokeTest] finished. errors={_errors}");
            EditorApplication.Exit(_errors > 0 ? 1 : 0);
        }
    }
}

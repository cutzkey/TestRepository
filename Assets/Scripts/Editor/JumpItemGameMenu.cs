using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JumpItemGame.EditorTools
{
    public static class JumpItemGameMenu
    {
        const string ScenePath = "Assets/Scenes/Stage1.unity";

        [MenuItem("Tools/Jump Item Game/Build Stage 1 Scene", false, 0)]
        public static void BuildStage1Scene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.orthographic = true;
            cam.orthographicSize = 6.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.09f, 0.10f, 0.14f);
            cam.transform.position = new Vector3(0f, 2f, -10f);
            cam.gameObject.AddComponent<AudioListener>();

            new GameObject("GameBootstrap").AddComponent<StageBuilder>();

            System.IO.Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuild(ScenePath);

            EditorSceneManager.OpenScene(ScenePath);
            Debug.Log("[Jump Item Game] Stage1.unity を生成しました。Play を押すとステージが実行時に組み上がります。");
        }

        [MenuItem("Tools/Jump Item Game/Add Builder To Active Scene", false, 1)]
        public static void AddBuilderToActiveScene()
        {
            if (Object.FindAnyObjectByType<StageBuilder>() != null)
            {
                Debug.LogWarning("[Jump Item Game] このシーンには既に StageBuilder があります。");
                return;
            }
            var go = new GameObject("GameBootstrap");
            go.AddComponent<StageBuilder>();
            Undo.RegisterCreatedObjectUndo(go, "Add StageBuilder");
            Selection.activeGameObject = go;
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        static void AddSceneToBuild(string path)
        {
            var scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.Any(s => s.path == path)) return;
            scenes.Insert(0, new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}

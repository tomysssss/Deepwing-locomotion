using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// A small room to try the movement in: floor, walls, steps, a pillar to swing round and the player.
public static class SceneSetup
{
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var sun = new GameObject("Light").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(50, 330, 0);
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        Material Colour(string name, Color c)
        {
            var m = new Material(shader);
            m.SetColor("_BaseColor", c);
            AssetDatabase.CreateAsset(m, "Assets/Movement/" + name + ".mat");
            return m;
        }
        var ground = Colour("Ground", new Color(0.35f, 0.37f, 0.4f));
        var wall = Colour("Wall", new Color(0.7f, 0.7f, 0.72f));
        var step = Colour("Step", new Color(0.85f, 0.55f, 0.2f));
        var room = new GameObject("Room").transform;
        void Box(string name, Vector3 at, Vector3 size, Material m)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(room);
            go.transform.position = at;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = m;
        }
        Box("Floor", new Vector3(0, -0.5f, 0), new Vector3(20, 1, 20), ground);
        foreach (float s in new[] { -10.25f, 10.25f })
        {
            Box("Wall", new Vector3(s, 3, 0), new Vector3(0.5f, 6, 20), wall);
            Box("Wall", new Vector3(0, 3, s), new Vector3(20, 6, 0.5f), wall);
        }
        for (int i = 0; i < 4; i++) Box("Step", new Vector3(3 + i * 1.5f, 0.25f + i * 0.3f, 5), new Vector3(1.3f, 0.5f + i * 0.6f, 1.5f), step);
        Box("Pillar", new Vector3(-4, 2, 4), new Vector3(0.8f, 4, 0.8f), step);
        PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Movement/Gorilla Player.prefab"), scene);

        var player = Object.FindAnyObjectByType<GorillaLocomotion.Player>();
        // something to see where your hands are
        foreach (var hand in new[] { player.leftHandFollower, player.rightHandFollower })
        {
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(ball.GetComponent<Collider>());
            ball.name = "Hand Ball";
            ball.layer = 2;
            ball.transform.SetParent(hand, false);
            ball.transform.localScale = Vector3.one * 0.1f;
            ball.GetComponent<Renderer>().sharedMaterial = step;
        }
        Debug.Log("SETUP head " + (player.headCollider != null) + " body " + (player.bodyCollider != null) + " hands " + (player.leftHandTransform != null && player.rightHandTransform != null)
                  + " followers " + (player.leftHandFollower != null && player.rightHandFollower != null) + " layers " + player.locomotionEnabledLayers.value
                  + " arm " + player.maxArmLength + " missing " + GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(player.gameObject));
        EditorSceneManager.SaveScene(scene, "Assets/Movement/MovementScene.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Movement/MovementScene.unity", true) };
        AssetDatabase.SaveAssets();
    }
}

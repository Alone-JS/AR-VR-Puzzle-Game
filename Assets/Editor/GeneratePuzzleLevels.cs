using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public static class GeneratePuzzleLevels
{
    const string Folder = "Assets/Scenes/";
    static readonly Color Yellow = new Color(1f, .78f, .08f);
    static readonly Color Red = new Color(1f, .08f, .12f);
    static readonly Color Green = new Color(.1f, 1f, .28f);

    [MenuItem("Tools/Puzzle/Generate All Levels")]
    public static void Generate()
    {
        Level(1, new[] {
            "#############", "#P....#.....#", "#.....#..R..#", "#..N..D.....#",
            "#.....#.....#", "#.....#..N..#", "#.....D.....#", "#.....#.....#",
            "#..R..#.....#", "#.....D..N..#", "#.....#.....#", "#.....#....G#", "#############"
        }, 55);
        Level(2, new[] {
            "#############", "#P..........#", "#..###D###..#", "#..#.....#..#",
            "#..#..R..#..#", "#..D.....D..#", "#..#..N..#..#", "#..#.....#..#",
            "#..###D###..#", "#.....R.....#", "#..N........#", "#...........G#", "#############"
        }, 65);
        Level(3, new[] {
            "#############", "#P....#.....#", "#..R..D..N..#", "#.....#.....#",
            "###D#####D###", "#.....#.....#", "#..N..D..R..#", "#.....#.....#",
            "###D#####D###", "#.....#.....#", "#..R..D..N..#", "#.....#....G#", "#############"
        }, 75);
        Winner();
        EditorBuildSettings.scenes = new[] {
            new EditorBuildSettingsScene(Folder + "Level_1.unity", true),
            new EditorBuildSettingsScene(Folder + "Level_2.unity", true),
            new EditorBuildSettingsScene(Folder + "Level_3.unity", true),
            new EditorBuildSettingsScene(Folder + "Winner.unity", true)
        };
        AssetDatabase.SaveAssets();
        Debug.Log("Generated Level 1, Level 2, Level 3 and Winner.");
    }

    static void Level(int number, string[] rows, float seconds)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera camera = CameraObject(new Vector3(0, 30, -24), new Vector3(0, 0, 0));
        camera.orthographic = false;
        camera.fieldOfView = 55;
        LightObject();
        Cube("Floor", new Vector3(0, -.55f, 0), new Vector3(27, 1, 27), Color.black, false);
        Material wall = AssetDatabase.LoadAssetAtPath<Material>("Assets/Mats/wall.mat");
        GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Player.prefab");
        GameObject neonPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Neon Wall.prefab");
        for (int z = 0; z < rows.Length; z++)
        for (int x = 0; x < rows[z].Length; x++)
        {
            char tile = rows[z][x];
            Vector3 p = new Vector3((x - 6) * 2, 0, (6 - z) * 2);
            if (tile == '#')
            {
                GameObject wallObject = Cube("Wall", p + Vector3.up, new Vector3(2, 2, 2), Color.gray, true);
                if (wall) wallObject.GetComponent<Renderer>().sharedMaterial = wall;
            }
            else if (tile == 'D')
            {
                GameObject door = Cube("Yellow Door", p + Vector3.up, new Vector3(.45f, 2, 2), Yellow, true);
                YellowDoor animation = door.AddComponent<YellowDoor>();
                animation.phaseOffset = ((x + z) % 3) * 1.1f;
            }
            else if (tile == 'P')
                Spawn(playerPrefab, p + Vector3.up * .6f, "Player");
            else if (tile == 'G') GreenPortal(p);
            else if (tile == 'N')
            {
                GameObject hazard = Spawn(neonPrefab, p + Vector3.up, "Neon Hazard");
                foreach (Renderer renderer in hazard.GetComponentsInChildren<Renderer>()) renderer.sharedMaterial = Mat(Red);
            }
            else if (tile == 'R') RedSpinner(p);
        }
        Canvas canvas = CanvasObject();
        TextMeshProUGUI title = Label(canvas.transform, "LEVEL " + number, new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -30), new Vector2(230, 50), 32, Color.white);
        title.alignment = TextAlignmentOptions.Left;
        TextMeshProUGUI timer = Label(canvas.transform, "00:00", new Vector2(1, 1), new Vector2(1, 1), new Vector2(-30, -30), new Vector2(230, 50), 32, Color.white);
        timer.alignment = TextAlignmentOptions.Right;
        LevelTimer levelTimer = canvas.gameObject.AddComponent<LevelTimer>();
        levelTimer.timeLimit = seconds;
        levelTimer.timerText = timer;
        EditorSceneManager.SaveScene(scene, Folder + "Level_" + number + ".unity");
    }

    static void Winner()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera camera = CameraObject(new Vector3(0, 0, -10), Vector3.zero);
        camera.backgroundColor = new Color(.025f, .03f, .08f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        Canvas canvas = CanvasObject();
        TextMeshProUGUI text = Label(canvas.transform, "YOU WIN", new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(900, 220), 100, Green);
        text.alignment = TextAlignmentOptions.Center;
        EditorSceneManager.SaveScene(scene, Folder + "Winner.unity");
    }

    static GameObject Spawn(GameObject prefab, Vector3 position, string name)
    {
        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        obj.name = name;
        obj.transform.position = position;
        return obj;
    }

    static void RedSpinner(Vector3 position)
    {
        GameObject root = new GameObject("Red Spinner Hazard");
        root.transform.position = position + Vector3.up;
        BoxCollider hitbox = root.AddComponent<BoxCollider>();
        hitbox.isTrigger = true;
        hitbox.size = new Vector3(1.6f, 1.8f, 1.6f);
        MovingObstacle moving = root.AddComponent<MovingObstacle>();
        moving.moveDistance = 0.7f;
        moving.moveSpeed = 1.2f;
        moving.rotationSpeed = 130f;

        for (int i = 0; i < 3; i++)
        {
            GameObject blade = Shape(PrimitiveType.Cube, "Crystal Blade", root.transform,
                new Vector3(0, 0, 0), new Vector3(.28f, 1.65f, 1.65f), Red);
            blade.transform.localRotation = Quaternion.Euler(0, i * 60f, 30f);
        }
        Shape(PrimitiveType.Sphere, "Glowing Core", root.transform,
            Vector3.zero, new Vector3(.8f, .8f, .8f), new Color(1f, .4f, .1f));
    }

    static void GreenPortal(Vector3 position)
    {
        GameObject root = new GameObject("Green Portal Exit");
        root.transform.position = position;
        BoxCollider trigger = root.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.center = Vector3.up;
        trigger.size = new Vector3(1.8f, 2f, 1.8f);
        root.AddComponent<EndObject>();
        Shape(PrimitiveType.Cube, "Left Pillar", root.transform,
            new Vector3(-.8f, 1, 0), new Vector3(.25f, 2, .35f), Green);
        Shape(PrimitiveType.Cube, "Right Pillar", root.transform,
            new Vector3(.8f, 1, 0), new Vector3(.25f, 2, .35f), Green);
        Shape(PrimitiveType.Cube, "Portal Crown", root.transform,
            new Vector3(0, 2.05f, 0), new Vector3(1.9f, .3f, .4f), Green);
        Shape(PrimitiveType.Sphere, "Portal Light", root.transform,
            new Vector3(0, 1, 0), new Vector3(.55f, 1.15f, .3f), new Color(.3f, 1f, .7f));
    }

    static GameObject Shape(PrimitiveType primitive, string name, Transform parent,
        Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(primitive);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.GetComponent<Renderer>().sharedMaterial = Mat(color);
        return obj;
    }

    static GameObject Cube(string name, Vector3 position, Vector3 scale, Color color, bool collider)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        if (!collider) Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.GetComponent<Renderer>().sharedMaterial = Mat(color);
        return obj;
    }

    static Material Mat(Color color)
    {
        string key = ColorUtility.ToHtmlStringRGB(color);
        string path = "Assets/Mats/Generated_" + key + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat) return mat;
        mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", color * .7f);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static Camera CameraObject(Vector3 position, Vector3 target)
    {
        GameObject obj = new GameObject("Main Camera");
        obj.tag = "MainCamera";
        obj.transform.position = position;
        obj.transform.LookAt(target);
        Camera camera = obj.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(.04f, .05f, .1f);
        obj.AddComponent<AudioListener>();
        return camera;
    }

    static void LightObject()
    {
        GameObject obj = new GameObject("Directional Light");
        obj.transform.rotation = Quaternion.Euler(50, -30, 0);
        Light light = obj.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.4f;
    }

    static Canvas CanvasObject()
    {
        GameObject obj = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = obj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        obj.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        obj.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        return canvas;
    }

    static TextMeshProUGUI Label(Transform parent, string value, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, int fontSize, Color color)
    {
        GameObject obj = new GameObject(value, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = anchorMin;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        TextMeshProUGUI text = obj.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        return text;
    }
}

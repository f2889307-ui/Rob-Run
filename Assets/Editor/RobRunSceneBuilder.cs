using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class RobRunSceneBuilder
{
    [MenuItem("RobRun/Create Demo Scene")]
    public static void CreateScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject manager = new GameObject("GameManager");
        manager.AddComponent<GameManager>();

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0f, -0.5f, 0f);
        ground.transform.localScale = new Vector3(42f, 1f, 42f);
        ground.GetComponent<Renderer>().sharedMaterial = Material(new Color(0.25f, 0.29f, 0.25f));

        CreateWall("NorthWall", new Vector3(0f, 1f, 21f), new Vector3(42f, 2f, 1f));
        CreateWall("SouthWall", new Vector3(0f, 1f, -21f), new Vector3(42f, 2f, 1f));
        CreateWall("EastWall", new Vector3(21f, 1f, 0f), new Vector3(1f, 2f, 42f));
        CreateWall("WestWall", new Vector3(-21f, 1f, 0f), new Vector3(1f, 2f, 42f));

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1f, -12f);
        player.GetComponent<Renderer>().sharedMaterial = Material(new Color(0.15f, 0.8f, 0.25f));
        Rigidbody prb = player.AddComponent<Rigidbody>();
        prb.useGravity = false;
        prb.constraints = RigidbodyConstraints.FreezeRotation;
        player.AddComponent<PlayerController>();

        CreateObject("Safe_01", PrimitiveType.Cube, new Vector3(-8f, 0.8f, 5f), new Vector3(2f, 1.6f, 2f),
            SafeRobbery.InteractionType.Safe, 500, new Color(0.35f, 0.35f, 0.4f));
        CreateObject("Safe_02", PrimitiveType.Cube, new Vector3(8f, 0.8f, 7f), new Vector3(2f, 1.6f, 2f),
            SafeRobbery.InteractionType.Safe, 1000, new Color(0.35f, 0.35f, 0.4f));
        CreateObject("ShopSafe", PrimitiveType.Cube, new Vector3(0f, 0.8f, 13f), new Vector3(2f, 1.6f, 2f),
            SafeRobbery.InteractionType.Safe, 750, new Color(0.35f, 0.35f, 0.4f));

        CreateObject("LaunderingTable", PrimitiveType.Cube, new Vector3(0f, 0.6f, -15f), new Vector3(3f, 1.2f, 2f),
            SafeRobbery.InteractionType.LaunderingTable, 0, new Color(0.1f, 0.65f, 0.85f));
        CreateObject("WeaponShop", PrimitiveType.Cube, new Vector3(-5f, 0.6f, -15f), new Vector3(2f, 1.2f, 2f),
            SafeRobbery.InteractionType.WeaponShop, 0, new Color(0.8f, 0.65f, 0.1f));
        CreateObject("ArmorShop", PrimitiveType.Cube, new Vector3(5f, 0.6f, -15f), new Vector3(2f, 1.2f, 2f),
            SafeRobbery.InteractionType.ArmorShop, 0, new Color(0.15f, 0.45f, 0.8f));

        CreatePolice(new Vector3(-12f, 1f, 0f));
        CreatePolice(new Vector3(12f, 1f, 0f));
        CreatePolice(new Vector3(0f, 1f, 15f));

        GameObject cameraObject = new GameObject("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = player.transform.position + new Vector3(0f, 17f, -11f);
        cameraObject.transform.rotation = Quaternion.Euler(58f, 0f, 0f);
        cameraObject.AddComponent<AudioListener>();
        CameraFollow follow = cameraObject.AddComponent<CameraFollow>();
        follow.target = player.transform;

        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        GameObject canvasObject = new GameObject("Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();
        canvasObject.AddComponent<UIManager>();

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        string scenePath = "Assets/RobRunDemo.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = player;
    }

    private static void CreateWall(string name, Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.GetComponent<Renderer>().sharedMaterial = Material(new Color(0.17f, 0.19f, 0.22f));
    }

    private static void CreateObject(string name, PrimitiveType primitive, Vector3 position, Vector3 scale,
        SafeRobbery.InteractionType type, int reward, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(primitive);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = Material(color);
        SafeRobbery robbery = obj.AddComponent<SafeRobbery>();
        robbery.interactionType = type;
        robbery.reward = reward;
    }

    private static void CreatePolice(Vector3 position)
    {
        GameObject officer = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        officer.name = "Police";
        officer.transform.position = position;
        officer.GetComponent<Renderer>().sharedMaterial = Material(new Color(0.1f, 0.25f, 0.85f));
        Rigidbody rb = officer.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        officer.AddComponent<PoliceAI>();
    }

    private static Material Material(Color color)
    {
        Material material = new Material(Shader.Find("Standard"));
        material.color = color;
        return material;
    }
}

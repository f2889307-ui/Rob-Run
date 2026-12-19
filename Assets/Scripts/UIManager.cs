using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    public Vector2 MoveInput { get; private set; }

    private Text hud;
    private RectTransform stickBase;
    private RectTransform stickKnob;
    private PlayerController player;
    private const float StickRadius = 65f;

    private void Awake() { Instance = this; }

    private void Start()
    {
        player = FindObjectOfType<PlayerController>();
        EnsureEventSystem();
        BuildUI();
        Refresh();
    }

    private void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }

    private void BuildUI()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = GetComponent<CanvasScaler>();
        if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        if (GetComponent<GraphicRaycaster>() == null) gameObject.AddComponent<GraphicRaycaster>();

        hud = MakeText("HUD", transform, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(25f, -20f), new Vector2(600f, 230f), 30, TextAnchor.UpperLeft);

        CreateJoystick();
        CreateButton("FIRE", new Vector2(1f, 0f), new Vector2(-175f, 165f), new Vector2(190f, 115f), Shoot);
        CreateButton("MASK", new Vector2(1f, 0f), new Vector2(-175f, 300f), new Vector2(190f, 95f), ToggleMask);
        CreateButton("INTERACT", new Vector2(1f, 0f), new Vector2(-175f, 420f), new Vector2(220f, 95f), Interact);
        CreateButton("WEAPON", new Vector2(1f, 1f), new Vector2(-165f, -130f), new Vector2(190f, 75f), BuyWeapon);
        CreateButton("ARMOR", new Vector2(1f, 1f), new Vector2(-165f, -220f), new Vector2(190f, 75f), BuyArmor);
    }

    private Text MakeText(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
        Text text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private void CreateButton(string label, Vector2 anchor, Vector2 position, Vector2 size,
        UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(label);
        go.transform.SetParent(transform, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
        Image image = go.AddComponent<Image>();
        image.color = new Color(0.08f, 0.08f, 0.08f, 0.82f);
        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        Text labelText = MakeText("Label", go.transform, Vector2.zero, Vector2.one,
            Vector2.zero, Vector2.zero, 25, TextAnchor.MiddleCenter);
        labelText.text = label;
        labelText.rectTransform.offsetMin = Vector2.zero;
        labelText.rectTransform.offsetMax = Vector2.zero;
    }

    private void CreateJoystick()
    {
        GameObject baseObject = new GameObject("JoystickBase");
        baseObject.transform.SetParent(transform, false);
        stickBase = baseObject.AddComponent<RectTransform>();
        stickBase.anchorMin = Vector2.zero;
        stickBase.anchorMax = Vector2.zero;
        stickBase.pivot = new Vector2(0.5f, 0.5f);
        stickBase.anchoredPosition = new Vector2(180f, 180f);
        stickBase.sizeDelta = new Vector2(220f, 220f);
        Image baseImage = baseObject.AddComponent<Image>();
        baseImage.color = new Color(0.2f, 0.2f, 0.2f, 0.65f);

        GameObject knob = new GameObject("JoystickKnob");
        knob.transform.SetParent(baseObject.transform, false);
        stickKnob = knob.AddComponent<RectTransform>();
        stickKnob.anchorMin = new Vector2(0.5f, 0.5f);
        stickKnob.anchorMax = new Vector2(0.5f, 0.5f);
        stickKnob.pivot = new Vector2(0.5f, 0.5f);
        stickKnob.sizeDelta = new Vector2(90f, 90f);
        Image knobImage = knob.AddComponent<Image>();
        knobImage.color = new Color(0.85f, 0.85f, 0.85f, 0.9f);

        EventTrigger trigger = baseObject.AddComponent<EventTrigger>();
        AddTrigger(trigger, EventTriggerType.PointerDown, OnStick);
        AddTrigger(trigger, EventTriggerType.Drag, OnStick);
        AddTrigger(trigger, EventTriggerType.PointerUp, OnStickRelease);
    }

    private void AddTrigger(EventTrigger trigger, EventTriggerType type, System.Action<PointerEventData> callback)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = type;
        entry.callback.AddListener(data => callback((PointerEventData)data));
        trigger.triggers.Add(entry);
    }

    private void OnStick(PointerEventData data)
    {
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            stickBase, data.position, data.pressEventCamera, out local)) return;

        MoveInput = Vector2.ClampMagnitude(local / StickRadius, 1f);
        stickKnob.anchoredPosition = MoveInput * StickRadius;
    }

    private void OnStickRelease(PointerEventData data)
    {
        MoveInput = Vector2.zero;
        stickKnob.anchoredPosition = Vector2.zero;
    }

    private void Shoot() { if (player != null) player.Shoot(); }
    private void ToggleMask() { if (player != null) player.ToggleMask(); }
    private void Interact() { if (GameManager.Instance != null) GameManager.Instance.Interact(); }
    private void BuyWeapon() { if (GameManager.Instance != null) GameManager.Instance.BuyWeapon(); }
    private void BuyArmor() { if (GameManager.Instance != null) GameManager.Instance.BuyArmor(); }

    public void Refresh()
    {
        if (hud == null || GameManager.Instance == null) return;
        GameManager gm = GameManager.Instance;
        hud.text = "BANK: $" + gm.BankMoney +
                   "\nDIRTY: $" + gm.DirtyMoney +
                   "\nHP: " + gm.Health + "/" + gm.MaxHealth +
                   "\nWEAPON: " + gm.WeaponLevel +
                   "\nARMOR: " + gm.ArmorLevel +
                   "\nALARM: " + (gm.AlarmActive ? "ACTIVE" : "OFF");
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Quits the game from inside VR. Sits on top of the cupboard, left of the Replay tutorial button.
/// Grab it (near or with the ray) once and the label asks you to confirm; grab it again within
/// Confirm Window seconds to quit. A single accidental grab never closes the game.
/// In the Unity Editor it stops Play mode instead.
/// Needs a Collider on the same object. An XR Simple Interactable is added automatically if missing.
/// </summary>
[RequireComponent(typeof(Collider))]
public class ExitGameButton : MonoBehaviour
{
    [SerializeField] private string label = "Exit game";
    [SerializeField] private string confirmLabel = "Grab again to exit";
    [Tooltip("Seconds the second grab has to come within.")]
    [SerializeField] private float confirmWindow = 3f;
    [Tooltip("Label height above the button, in metres.")]
    [SerializeField] private float labelOffset = 0.06f;
    [Tooltip("Label text height, in metres.")]
    [SerializeField] private float labelTextHeight = 0.025f;
    [Tooltip("Button colour (overrides the material's base colour on this button only).")]
    [SerializeField] private Color color = new Color(0.85f, 0.12f, 0.1f);
    [SerializeField] private Color confirmColor = new Color(1f, 0.85f, 0.1f);

    private XRSimpleInteractable interactable;
    private Transform labelRoot;
    private TextMeshProUGUI text;
    private Renderer rend;
    private MaterialPropertyBlock block;
    private float armedUntil = -1f;
    private bool quitting;

    private bool Armed => Time.time < armedUntil;

    private void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        if (interactable == null) interactable = gameObject.AddComponent<XRSimpleInteractable>();
        interactable.selectEntered.AddListener(OnPressed);

        rend = GetComponent<Renderer>();
        block = new MaterialPropertyBlock();
        BuildLabel();
        ShowState(false);
    }

    private void OnDestroy()
    {
        if (interactable != null) interactable.selectEntered.RemoveListener(OnPressed);
        if (labelRoot != null) Destroy(labelRoot.gameObject);
    }

    private void OnPressed(SelectEnterEventArgs args)
    {
        if (quitting) return;
        Haptic(args, Armed ? 0.8f : 0.4f, 0.1f);

        if (!Armed)
        {
            armedUntil = Time.time + confirmWindow;
            ShowState(true);
            return;
        }

        quitting = true;
        if (text != null) text.text = "Goodbye!";
        Quit();
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void Update()
    {
        // Confirmation timed out: back to normal.
        if (!quitting && armedUntil > 0f && !Armed)
        {
            armedUntil = -1f;
            ShowState(false);
        }
    }

    private void LateUpdate()
    {
        if (labelRoot == null) return;
        labelRoot.position = transform.position + Vector3.up * labelOffset;
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 away = labelRoot.position - cam.transform.position;
            away.y = 0f;
            if (away.sqrMagnitude > 0.0001f) labelRoot.rotation = Quaternion.LookRotation(away, Vector3.up);
        }
    }

    private void ShowState(bool armed)
    {
        if (text != null) text.text = armed ? confirmLabel : label;
        if (rend != null)
        {
            Color c = armed ? confirmColor : color;
            rend.GetPropertyBlock(block);
            block.SetColor("_BaseColor", c);   // URP Lit
            block.SetColor("_Color", c);       // Built-in / fallback
            rend.SetPropertyBlock(block);
        }
    }

    private static void Haptic(SelectEnterEventArgs args, float amplitude, float duration)
    {
        if (args.interactorObject == null) return;
        HapticImpulsePlayer p = args.interactorObject.transform.GetComponentInParent<HapticImpulsePlayer>();
        if (p != null) p.SendHapticImpulse(amplitude, duration);
    }

    private void BuildLabel()
    {
        const float ppm = 1000f;
        var go = new GameObject($"{name} Label", typeof(RectTransform));
        labelRoot = go.transform;
        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = new Vector2(0.22f, 0.06f) * ppm;
        rt.localScale = Vector3.one / ppm;

        var textGo = new GameObject("Text", typeof(RectTransform));
        textGo.transform.SetParent(go.transform, false);
        var trt = (RectTransform)textGo.transform;
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;

        text = textGo.AddComponent<TextMeshProUGUI>();
        text.text = label;
        text.fontSize = labelTextHeight * ppm;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.outlineWidth = 0.2f;
        text.outlineColor = Color.black;
        text.raycastTarget = false;
    }
}

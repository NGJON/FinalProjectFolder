// XRFeedback_EmissionDirect.cs
// Attached to each XR interactable that i want to highlight, which will include a pick up and drop sounds and considering a hightlight sound too if not too distracting.

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRBaseInteractable))]
public class XRFeedback_EmissionDirect : MonoBehaviour
{
    public AudioSource sfx;
    public AudioClip hoverClip;
    public AudioClip grabClip;
    public AudioClip placeClip;

    public Renderer targetRenderer;
    public Color emissionColor = new Color(0f, 1f, 1f); // (cyan)
    [Range(0f, 10f)] public float emissionIntensity = 3.5f;

    XRBaseInteractable interactable;
    Material[] runtimeMats;      
    Color[] originalEmission;    
    static readonly int EmissionColorID = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
        interactable.hoverEntered.AddListener(_ => OnHover(true));
        interactable.hoverExited.AddListener(_ => OnHover(false));
        interactable.selectEntered.AddListener(_ => OnGrab());
        interactable.selectExited.AddListener(_ => OnRelease());

        if (!sfx) sfx = GetComponent<AudioSource>();
        if (!targetRenderer) targetRenderer = GetComponentInChildren<Renderer>(true);

        // Get per-instance materials
        runtimeMats = targetRenderer ? targetRenderer.materials : null;

        if (runtimeMats != null && runtimeMats.Length > 0)
        {
            originalEmission = new Color[runtimeMats.Length];
            for (int i = 0; i < runtimeMats.Length; i++)
            {
                var m = runtimeMats[i];
                if (!m.IsKeywordEnabled("_EMISSION"))
                    m.EnableKeyword("_EMISSION");

                // Read current emission color if present, else assume black
                if (m.HasProperty(EmissionColorID))
                    originalEmission[i] = m.GetColor(EmissionColorID);
                else
                    originalEmission[i] = Color.black;
            }
        }
        else
        {
            Debug.LogWarning($"[{name}] XRFeedback_EmissionDirect: No renderer/materials found.");
        }
    }

    void OnHover(bool on)
    {
        if (sfx && hoverClip) sfx.PlayOneShot(hoverClip);
        SetEmission(on ? emissionColor * emissionIntensity : (Color?)null);
    }

    void OnGrab()
    {
        if (sfx && grabClip) sfx.PlayOneShot(grabClip);
    }

    void OnRelease()
    {
        if (sfx && placeClip) sfx.PlayOneShot(placeClip);
        RestoreEmission();
    }

    void SetEmission(Color? c)
    {
        if (runtimeMats == null) return;
        for (int i = 0; i < runtimeMats.Length; i++)
        {
            var m = runtimeMats[i];
            if (!m.HasProperty(EmissionColorID)) continue;
            m.EnableKeyword("_EMISSION");
            m.SetColor(EmissionColorID, c.HasValue ? c.Value : originalEmission[i]);
        }
    }

    void RestoreEmission()
    {
        if (runtimeMats == null || originalEmission == null) return;
        for (int i = 0; i < runtimeMats.Length; i++)
        {
            var m = runtimeMats[i];
            if (!m.HasProperty(EmissionColorID)) continue;
            m.SetColor(EmissionColorID, originalEmission[i]);
        }
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (!targetRenderer) targetRenderer = GetComponentInChildren<Renderer>(true);
    }
#endif
}

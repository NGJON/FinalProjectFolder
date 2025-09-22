using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CoffinObjectInteraction : MonoBehaviour
{

    public AudioClip spookySound;
    // Duration the lights stay off
    public float lightOffDuration = 3f;
    // All lights to toggle (environmental lights)
    public Light[] lightsToControl;
    // Threshold to detect lid movement
    public float movementThreshold = 0.5f;


    public GameObject zombie;
    public GameObject lid;

    private AudioSource audioSource;

    // Prevent multiple triggers
    private bool hasTriggered = false;
    // Track the lid's last position
    private Vector3 lastPosition;
    // Track the lid's last rotation
    private Quaternion lastRotation;
    // Array to hold all zombie renderers
    private SkinnedMeshRenderer[] zombieRenderers;
    // Animator to control animation
    private Animator zombieAnimator;

    // cache original per-light state so we can fully restore after blackout
    private struct LightState
    {
        public bool enabled;
        public float intensity;
        public Color color;
    }

    // dictionary holding original states for each controlled light
    private Dictionary<Light, LightState> originalLightStates = new Dictionary<Light, LightState>();

    // cache environment/sky/reflections to implement true blackout and restore
    private AmbientMode prevAmbientMode;
    private Color prevAmbientLight;
    private Material prevSkybox;
    private float prevReflectionIntensity;
    private float prevAmbientIntensity;

    // auto-detect and cache all Volume components so we can disable/restore them
    private List<Behaviour> cachedVolumes = new List<Behaviour>();
    private List<bool> cachedVolumeEnabledStates = new List<bool>();

    //  hold flicker coroutine so we can stop it before restoring
    private Coroutine flickerRoutine;

    private void Start()
    {
        // Ensure the object has an AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Record initial position and rotation of the lid.
        if (lid != null)
        {
            lastPosition = lid.transform.position;
            lastRotation = lid.transform.rotation;
        }

        // Get all renderers in the zombie's hierarchy
        if (zombie != null)
        {
            zombieRenderers = zombie.GetComponentsInChildren<SkinnedMeshRenderer>();
            zombieAnimator = zombie.GetComponent<Animator>();

            // Make all renderers invisible
            foreach (var renderer in zombieRenderers)
            {
                renderer.enabled = false;
            }
        }

        //Added: cache current light states at start so we can restore later
        CacheOriginalLightStates();
    }

    private void Update()
    {
        // Check for significant movement
        if (!hasTriggered && HasLidMoved())
        {
            Debug.Log("Lid has moved significantly. Triggering spooky interaction.");
            // Prevent multiple triggers
            hasTriggered = true;
            // Start the coroutine to handle the spooky interaction
            StartCoroutine(HandleSpookyInteraction());
        }
    }

    private bool HasLidMoved()
    {
        // Check if the lid has moved or rotated significantly
        // --- Bugfix: compare the lid's transform rather than this object's transform
        float positionDelta = Vector3.Distance(lid.transform.position, lastPosition);
        float rotationDelta = Quaternion.Angle(lid.transform.rotation, lastRotation);

        // Update last position and rotation
        lastPosition = lid.transform.position;
        lastRotation = lid.transform.rotation;

        return positionDelta > movementThreshold || rotationDelta > movementThreshold;
    }

    private IEnumerator FlickerLights()
    {
        // A for loop to make the lights flicker 5 times
        for (int i = 0; i < 5; i++)
        {
            foreach (Light light in lightsToControl)
            {
                if (light != null)
                {
                    // Toggle light enabled state
                    light.enabled = !light.enabled;
                }
            }
            // Short flicker delay
            yield return new WaitForSeconds(0.2f);
        }
    }

    private IEnumerator HandleSpookyInteraction()
    {
        // Start the coroutine to flicker the lights
        if (flickerRoutine != null)
        {
            StopCoroutine(flickerRoutine);
            flickerRoutine = null;
        }
        flickerRoutine = StartCoroutine(FlickerLights());

        // Turn off all lights
        foreach (Light light in lightsToControl)
        {
            if (light != null)
            {
                light.enabled = false;
            }
        }

        // true blackout (ambient/skybox/reflections off) with auto Volume disable and caching so we can restore
        CacheAndDarkenEnvironment();

        // Turn off environment lighting
        RenderSettings.ambientLight = Color.black;

        // Play spooky sound
        if (spookySound != null)
        {
            audioSource.PlayOneShot(spookySound);
        }

        // Make the zombie visible and play animation
        if (zombieRenderers != null)
        {
            foreach (var renderer in zombieRenderers)
            {
                // Make all body parts visible
                renderer.enabled = true;
            }
        }

        if (zombieAnimator != null)
        {
            // Play Z_Attack animation
            zombieAnimator.Play("Z_Attack");
        }

        // Wait for the specified duration
        yield return new WaitForSeconds(lightOffDuration);

        // Stop any remaining flicker to avoid re-toggling after restore
        if (flickerRoutine != null)
        {
            StopCoroutine(flickerRoutine);
            flickerRoutine = null;
        }

        // Turn the lights back on
        RestoreLightsToOriginal();

        // Restore environment lighting to RGB(56, 56, 78)
        // RenderSettings.ambientLight = new Color(56f / 255f, 56f / 255f, 78f / 255f);
        RestoreEnvironment();

        // Make the zombie invisible again
        if (zombieRenderers != null)
        {
            foreach (var renderer in zombieRenderers)
            {
                // Hide all body parts
                renderer.enabled = false;
            }
        }

        // Reset lid physics to ensure it falls naturally
        ResetLidPhysics();
    }

    private void ResetLidPhysics()
    {
        if (lid != null)
        {
            Rigidbody lidRb = lid.GetComponent<Rigidbody>();
            if (lidRb != null)
            {
                // Had some issue with the lid either falling through the floor, refusing to rise or getting stuck in the air. 
                Debug.Log($"Resetting lid physics: Kinematic={lidRb.isKinematic}, Gravity={lidRb.useGravity}");
                lidRb.isKinematic = false;
                lidRb.useGravity = true;
            }
        }
    }

    private void CacheOriginalLightStates()
    {
        originalLightStates.Clear();
        if (lightsToControl == null) return;

        foreach (var l in lightsToControl)
        {
            if (!l) continue;
            originalLightStates[l] = new LightState
            {
                enabled = l.enabled,
                intensity = l.intensity,
                color = l.color
            };
        }
    }

    private void RestoreLightsToOriginal()
    {
        if (lightsToControl == null) return;

        foreach (var l in lightsToControl)
        {
            if (!l) continue;

            if (originalLightStates.TryGetValue(l, out var s))
            {
                l.enabled = s.enabled;
                l.intensity = s.intensity;
                l.color = s.color;
            }
            else
            {
                l.enabled = true;
            }
        }
    }

    private void CacheAndDarkenEnvironment()
    {
        // Cache current environment settings
        prevAmbientMode = RenderSettings.ambientMode;
        prevAmbientLight = RenderSettings.ambientLight;
        prevSkybox = RenderSettings.skybox;
        prevReflectionIntensity = RenderSettings.reflectionIntensity;
        prevAmbientIntensity = RenderSettings.ambientIntensity;

        // Auto-detect all Volume components in the scene (URP/HDRP Global/Local)
        cachedVolumes.Clear();
        cachedVolumeEnabledStates.Clear();

        var allBehaviours = GameObject.FindObjectsOfType<Behaviour>(true);
        foreach (var b in allBehaviours)
        {
            if (!b) continue;

            // Treat any Behaviour whose type name is "Volume" as a Volume (no hard dependency on URP/HDRP assemblies)
            if (b.GetType().Name == "Volume")
            {
                cachedVolumes.Add(b);
                cachedVolumeEnabledStates.Add(b.enabled);
                b.enabled = false;
            }
        }

        // Force flat black ambient, remove skybox, and kill reflections
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Color.black;
        RenderSettings.ambientIntensity = 0f;
        RenderSettings.skybox = null;
        RenderSettings.reflectionIntensity = 0f;

        // Apply immediately
        DynamicGI.UpdateEnvironment();

        // Debug logging to verify at runtime
        Debug.Log($"[Blackout] Volumes disabled: {cachedVolumes.Count}, AmbientMode={RenderSettings.ambientMode}, AmbientIntensity={RenderSettings.ambientIntensity}, Reflections={RenderSettings.reflectionIntensity}");
    }

    private void RestoreEnvironment()
    {
        // Restore cached environment settings exactly
        RenderSettings.ambientMode = prevAmbientMode;
        RenderSettings.ambientLight = prevAmbientLight;
        RenderSettings.ambientIntensity = prevAmbientIntensity;
        RenderSettings.skybox = prevSkybox;
        RenderSettings.reflectionIntensity = prevReflectionIntensity;

        // Re-enable all previously-cached Volume components
        for (int i = 0; i < cachedVolumes.Count; i++)
        {
            var b = cachedVolumes[i];
            if (!b) continue;
            bool wasEnabled = cachedVolumeEnabledStates[i];
            b.enabled = wasEnabled;
        }

        // Apply immediately
        DynamicGI.UpdateEnvironment();

        // Debug logging to verify values came back
        Debug.Log($"[Restore] Volumes restored: {cachedVolumes.Count}, AmbientMode={RenderSettings.ambientMode}, AmbientIntensity={RenderSettings.ambientIntensity}, Reflections={RenderSettings.reflectionIntensity}");
    }
}

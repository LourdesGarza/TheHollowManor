// The Hollow Manor - Comfort Vignette
// Milestone 5 comfort feature (Iris Meneses Valencia)
//
// Narrows the player's view with a soft dark ring while they move or turn
// with the joystick (or dash). This reduces motion sickness in VR.
//
// It watches the XR Origin (the rig), NOT the headset. That means:
//   - Joystick movement, smooth turning and dash  -> vignette appears
//   - Walking around in real life / looking around -> no vignette
//   - Teleport and snap turn (instant jumps)        -> ignored (they don't cause sickness)
//
// You don't need to place this in a scene: ComfortSettings creates it automatically
// and re-attaches it to the new XR Origin every time a room scene loads.

using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Rendering;

namespace HollowManor.Comfort
{
    [DisallowMultipleComponent]
    public class ComfortVignette : MonoBehaviour
    {
        const string ShaderName = "HollowManor/ComfortVignette";

        [Header("References (found automatically if left empty)")]
        [Tooltip("The headset camera inside the XR Origin.")]
        public Camera xrCamera;

        [Tooltip("The XR Origin root object. Its movement = artificial locomotion.")]
        public Transform xrOrigin;

        [Tooltip("Optional. The shader is also loaded from Assets/Scripts/Comfort/Resources.")]
        public Shader vignetteShader;

        [Header("Look")]
        public Color vignetteColor = Color.black;

        [Tooltip("How much clear view is left in the centre at full strength (half-angle, degrees). Smaller = stronger tunnel.")]
        [Range(15f, 60f)] public float apertureDegrees = 20f;

        [Tooltip("Half-angle where the vignette starts to appear. Must be inside the headset's field of view (Quest 3 is about 50 degrees).")]
        [Range(35f, 60f)] public float startDegrees = 45f;

        [Tooltip("Softness of the vignette edge.")]
        [Range(0.02f, 0.5f)] public float feather = 0.15f;

        [Header("When the vignette appears")]
        [Tooltip("Movement speed (m/s) where the vignette starts to appear.")]
        public float moveSpeedStart = 0.2f;
        [Tooltip("Movement speed (m/s) where the vignette is at full strength.")]
        public float moveSpeedFull = 1.5f;
        [Tooltip("Turn speed (deg/s) where the vignette starts to appear.")]
        public float turnSpeedStart = 15f;
        [Tooltip("Turn speed (deg/s) where the vignette is at full strength.")]
        public float turnSpeedFull = 60f;

        [Tooltip("Jumps larger than this in one frame (teleports) are ignored.")]
        public float maxStepDistance = 1.0f;
        [Tooltip("Rotations larger than this in one frame (snap turns) are ignored.")]
        public float maxStepAngle = 20f;

        public float fadeInTime = 0.15f;
        public float fadeOutTime = 0.35f;

        [Header("Strength (controlled by ComfortSettings)")]
        public bool vignetteEnabled = true;
        [Range(0f, 1f)] public float strength = 0.65f;

        /// <summary>Current vignette amount, 0 (hidden) to 1 (full).</summary>
        public float CurrentIntensity { get; private set; }

        // The vignette is a quad in front of the eyes. Its edge sits at 65 degrees
        // from the centre of view, which is outside the Quest 3 field of view.
        const float QuadDistance = 0.5f;
        const float QuadEdgeDegrees = 65f;

        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly int RadiusId = Shader.PropertyToID("_Radius");
        static readonly int FeatherId = Shader.PropertyToID("_Feather");

        GameObject quadObject;
        MeshRenderer quadRenderer;
        Material material;
        bool shaderErrorLogged;

        Vector3 lastPosition;
        float lastYaw;
        bool hasLastPose;
        float smoothedMoveSpeed;
        float smoothedTurnSpeed;

        float previewTimer;
        float previewStrength;

        void OnEnable()
        {
            hasLastPose = false;
        }

        void Start()
        {
            Rebind();
        }

        /// <summary>
        /// Find the XR camera / XR Origin in the current scene and attach the vignette to it.
        /// Called automatically on start and after every scene load.
        /// </summary>
        public void Rebind()
        {
            // Old references are destroyed when the previous room scene unloads.
            if (xrCamera == null || xrOrigin == null)
            {
                xrCamera = null;
                xrOrigin = null;

                XROrigin origin = FindFirstObjectByType<XROrigin>();
                if (origin != null)
                {
                    xrCamera = origin.Camera;
                    xrOrigin = origin.Origin != null ? origin.Origin.transform : origin.transform;
                }
                else
                {
                    xrCamera = Camera.main;
                    if (xrCamera != null)
                    {
                        Transform offset = xrCamera.transform.parent;
                        xrOrigin = (offset != null && offset.parent != null) ? offset.parent : offset;
                    }
                }
            }

            hasLastPose = false;
            CurrentIntensity = 0f;

            if (xrCamera == null || xrOrigin == null)
            {
                // Scenes without a player rig (e.g. a loading scene) are fine: just stay hidden.
                if (quadRenderer != null) quadRenderer.enabled = false;
                return;
            }

            if (!EnsureMaterial()) return;

            if (quadObject == null)
            {
                BuildQuad();
            }
            else if (quadObject.transform.parent != xrCamera.transform)
            {
                AttachQuadToCamera();
            }
        }

        bool EnsureMaterial()
        {
            if (material != null) return true;
            if (vignetteShader == null) vignetteShader = Shader.Find(ShaderName);
            if (vignetteShader == null)
            {
                if (!shaderErrorLogged)
                {
                    Debug.LogError("[ComfortVignette] Shader '" + ShaderName + "' not found. Make sure " +
                                   "ComfortVignette.shader is in Assets/Scripts/Comfort/Resources.", this);
                    shaderErrorLogged = true;
                }
                return false;
            }
            material = new Material(vignetteShader) { name = "Comfort Vignette (runtime)" };
            return true;
        }

        void BuildQuad()
        {
            quadObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quadObject.name = "Comfort Vignette (runtime)";

            Collider col = quadObject.GetComponent<Collider>();
            if (col != null) Destroy(col);

            quadRenderer = quadObject.GetComponent<MeshRenderer>();
            quadRenderer.shadowCastingMode = ShadowCastingMode.Off;
            quadRenderer.receiveShadows = false;
            quadRenderer.lightProbeUsage = LightProbeUsage.Off;
            quadRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            quadRenderer.sharedMaterial = material;
            quadRenderer.enabled = false;

            AttachQuadToCamera();
        }

        void AttachQuadToCamera()
        {
            quadObject.transform.SetParent(xrCamera.transform, false);
            float distance = Mathf.Max(QuadDistance, xrCamera.nearClipPlane + 0.05f);
            float size = 2f * distance * Mathf.Tan(QuadEdgeDegrees * Mathf.Deg2Rad);
            quadObject.transform.localPosition = new Vector3(0f, 0f, distance);
            quadObject.transform.localRotation = Quaternion.identity;
            quadObject.transform.localScale = new Vector3(size, size, 1f);
            quadObject.layer = PickVisibleLayer(xrCamera);
            quadRenderer.enabled = false;
        }

        static int PickVisibleLayer(Camera cam)
        {
            int layer = cam.gameObject.layer;
            if ((cam.cullingMask & (1 << layer)) != 0) return layer;
            for (int i = 0; i < 32; i++)
            {
                if ((cam.cullingMask & (1 << i)) != 0) return i;
            }
            return 0;
        }

        // LateUpdate so locomotion has already moved the rig this frame.
        void LateUpdate()
        {
            if (quadRenderer == null || xrOrigin == null || xrCamera == null) return;

            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            Vector3 position = xrOrigin.position;
            float yaw = xrOrigin.eulerAngles.y;

            float rawMove = 0f;
            float rawTurn = 0f;
            if (hasLastPose)
            {
                float step = Vector3.Distance(position, lastPosition);
                float turn = Mathf.Abs(Mathf.DeltaAngle(lastYaw, yaw));
                if (step <= maxStepDistance) rawMove = step / dt;   // ignore teleports
                if (turn <= maxStepAngle) rawTurn = turn / dt;      // ignore snap turns
            }
            lastPosition = position;
            lastYaw = yaw;
            hasLastPose = true;

            // Light smoothing so physics/frame timing doesn't make the vignette flicker.
            float k = 1f - Mathf.Exp(-15f * dt);
            smoothedMoveSpeed = Mathf.Lerp(smoothedMoveSpeed, rawMove, k);
            smoothedTurnSpeed = Mathf.Lerp(smoothedTurnSpeed, rawTurn, k);

            float moveAmount = Mathf.InverseLerp(moveSpeedStart, moveSpeedFull, smoothedMoveSpeed);
            float turnAmount = Mathf.InverseLerp(turnSpeedStart, turnSpeedFull, smoothedTurnSpeed);
            float target = Mathf.Max(moveAmount, turnAmount) * (vignetteEnabled ? strength : 0f);

            if (previewTimer > 0f)
            {
                previewTimer -= dt;
                target = Mathf.Max(target, previewStrength);
            }

            float time = target > CurrentIntensity ? fadeInTime : fadeOutTime;
            CurrentIntensity = Mathf.MoveTowards(CurrentIntensity, target, dt / Mathf.Max(time, 0.0001f));

            ApplyToMaterial();
        }

        void ApplyToMaterial()
        {
            bool show = CurrentIntensity > 0.001f;
            quadRenderer.enabled = show;
            if (!show) return;

            // Work in view angles so every level is visible inside the headset's field of view:
            // intensity 0 -> clear view up to startDegrees, intensity 1 -> clear view only up to apertureDegrees.
            float clearAngle = Mathf.Lerp(startDegrees, apertureDegrees, CurrentIntensity);
            float clearRadius = Mathf.Tan(clearAngle * Mathf.Deg2Rad) / Mathf.Tan(QuadEdgeDegrees * Mathf.Deg2Rad);
            float radius = clearRadius + feather;

            material.SetColor(ColorId, vignetteColor);
            material.SetFloat(RadiusId, radius);
            material.SetFloat(FeatherId, feather);
        }

        /// <summary>Briefly show the vignette so the player can see the strength they picked.</summary>
        public void Preview(float previewAmount, float seconds = 1.2f)
        {
            previewStrength = Mathf.Clamp01(previewAmount);
            previewTimer = seconds;
        }

        void OnDisable()
        {
            CurrentIntensity = 0f;
            if (quadRenderer != null) quadRenderer.enabled = false;
        }

        void OnDestroy()
        {
            if (material != null) Destroy(material);
            if (quadObject != null) Destroy(quadObject);
        }
    }
}

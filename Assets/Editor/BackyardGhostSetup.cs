using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Editor helper: Tools > Hollow Manor > Set Up Backyard Ghost Mission.
/// Adds the ghost, the respawn point, the catch fade and the mission object to the yard scene,
/// puts the rusty key by the old well, and locks the kitchen door until the key is collected
/// (with a "locked" message in front of the player and the same door sounds the other rooms use).
/// Safe to run again: it reuses objects it already created instead of making duplicates.
/// </summary>
public static class BackyardGhostSetup
{
    private const string ScenePath = "Assets/Scenes/yard.unity";
    private const string GhostModelPath = "Assets/GhostNPC/ghostly_woman.glb";

    [MenuItem("Tools/Hollow Manor/Set Up Backyard Ghost Mission")]
    public static void Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            scene = EditorSceneManager.OpenScene(ScenePath);
        }

        GameObject rig = GameObject.Find("XR Origin (XR Rig)");
        Camera head = rig != null ? rig.GetComponentInChildren<Camera>(true) : null;
        if (rig == null || head == null)
        {
            Debug.LogError("Backyard setup: couldn't find 'XR Origin (XR Rig)' with a camera in the yard scene.");
            return;
        }

        // 1) Respawn point: where the player arrives from the kitchen (the XR Origin's start spot).
        GameObject respawn = FindOrCreate("GhostRespawnPoint", out bool respawnIsNew);
        if (respawnIsNew)
        {
            Vector3 p = rig.transform.position;
            respawn.transform.SetPositionAndRotation(
                new Vector3(p.x, p.y, p.z),
                Quaternion.Euler(0f, rig.transform.eulerAngles.y, 0f));
        }

        // 2) Black fade shown when the ghost catches the player.
        GameObject fade = FindOrCreate("GhostCatchFade", out _);
        Canvas canvas = GetOrAdd<Canvas>(fade);
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = head;
        canvas.planeDistance = 0.3f;
        canvas.sortingOrder = 1000;
        CanvasGroup group = GetOrAdd<CanvasGroup>(fade);
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;

        Transform black = fade.transform.Find("Black");
        if (black == null)
        {
            var go = new GameObject("Black", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(fade.transform, false);
            black = go.transform;
        }
        var rt = (RectTransform)black;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        Image image = black.GetComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = false;

        // 3) Mission object (handles catch -> fade -> respawn).
        GameObject missionGO = FindOrCreate("BackyardMission", out _);
        BackyardMission mission = GetOrAdd<BackyardMission>(missionGO);
        var missionSO = new SerializedObject(mission);
        missionSO.FindProperty("playerRig").objectReferenceValue = rig.transform;
        missionSO.FindProperty("playerHead").objectReferenceValue = head.transform;
        missionSO.FindProperty("respawnPoint").objectReferenceValue = respawn.transform;
        missionSO.FindProperty("fadeOverlay").objectReferenceValue = group;
        missionSO.ApplyModifiedPropertiesWithoutUndo();

        // 4) The rusty key goes by the old water well, out in the ghost's area.
        GameObject key = GameObject.Find("SM_key_shield");
        GameObject well = GameObject.Find("old_water_well");
        Vector3 ghostHome = new Vector3(-20f, 0f, -30f);
        if (well != null) ghostHome = well.transform.position + new Vector3(8f, 0f, 12f);
        if (key != null && well != null)
        {
            key.transform.position = well.transform.position + new Vector3(3f, 0.4f, 3f);
            if (PrefabUtility.IsPartOfPrefabInstance(key))
                PrefabUtility.RecordPrefabInstancePropertyModifications(key.transform);
        }
        else
        {
            Debug.LogWarning("Backyard setup: couldn't find SM_key_shield or old_water_well, key left where it was.");
        }

        // 5) The ghost: an empty root (moves/turns) with the model as a child (fixes the model's import rotation/scale).
        GameObject ghost = FindOrCreate("BackyardGhost", out bool ghostIsNew);
        if (ghostIsNew) ghost.transform.SetPositionAndRotation(ghostHome, Quaternion.identity);

        Transform modelTransform = ghost.transform.Find("ghostly_woman");
        if (modelTransform == null)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(GhostModelPath);
            if (model != null)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(model, scene);
                instance.name = "ghostly_woman";
                instance.transform.SetParent(ghost.transform, false);
                modelTransform = instance.transform;
            }
            else
            {
                Debug.LogWarning("Backyard setup: ghost model not found at " + GhostModelPath);
            }
        }
        if (modelTransform != null)
        {
            // The .glb imports lying down and 100x too big: stand it up, scale it, and face it along the root's forward (+Z).
            modelTransform.localPosition = Vector3.zero;
            modelTransform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            modelTransform.localScale = Vector3.one * 0.01f;
        }

        GhostPatrolChase ai = GetOrAdd<GhostPatrolChase>(ghost);
        var aiSO = new SerializedObject(ai);
        aiSO.FindProperty("patrolRadius").floatValue = 16f;
        aiSO.FindProperty("patrolSpeed").floatValue = 1.2f;
        aiSO.FindProperty("detectionRadius").floatValue = 6f;
        aiSO.FindProperty("loseRadius").floatValue = 9f;
        aiSO.FindProperty("chaseSpeed").floatValue = 2.2f; // player walks at 2.5 + dash, so escaping is possible
        aiSO.FindProperty("catchDistance").floatValue = 0.9f;
        aiSO.ApplyModifiedPropertiesWithoutUndo();

        // 6) Kitchen door stays locked until the rusty key is collected.
        GameObject doorGO = GameObject.Find("KitchenDoorTrigger");
        DoorTrigger door = doorGO != null ? doorGO.GetComponent<DoorTrigger>() : null;
        if (door != null)
        {
            var doorSO = new SerializedObject(door);
            doorSO.FindProperty("doorRequirement").enumValueIndex = (int)DoorTrigger.DoorRequirement.RustyKey;
            doorSO.ApplyModifiedPropertiesWithoutUndo();
        }
        else
        {
            Debug.LogWarning("Backyard setup: couldn't find KitchenDoorTrigger, door not locked.");
        }

        // 7) Locked-door message (shown by DoorTrigger when the player doesn't have the key yet) + door sounds.
        if (door != null)
        {
            TMP_Text messageText = CreateDoorMessage(head.transform, out GameObject messageCanvas);
            var doorSO = new SerializedObject(door);
            doorSO.FindProperty("doorMessageCanvas").objectReferenceValue = messageCanvas;
            doorSO.FindProperty("doorMessage").objectReferenceValue = messageText;
            var locked = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SoundEffects/DoorLocked.mp3");
            var unlock = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SoundEffects/DoorUnlock.mp3");
            if (locked != null) doorSO.FindProperty("lockedSound").objectReferenceValue = locked;
            if (unlock != null) doorSO.FindProperty("unlockSound").objectReferenceValue = unlock;
            doorSO.ApplyModifiedPropertiesWithoutUndo();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = ghost;
        Debug.Log("Backyard ghost mission set up and yard scene saved.");
    }

    /// <summary>
    /// Small world-space message that rides in front of the player's view (child of the head camera).
    /// Half a metre out so it isn't hidden behind the wall when the player is standing at the door.
    /// </summary>
    private static TMP_Text CreateDoorMessage(Transform head, out GameObject canvasGO)
    {
        Transform existing = head.Find("DoorMessageCanvas");
        if (existing != null)
        {
            canvasGO = existing.gameObject;
        }
        else
        {
            canvasGO = new GameObject("DoorMessageCanvas", typeof(RectTransform), typeof(Canvas));
            canvasGO.transform.SetParent(head, false);
        }

        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 500;

        var canvasRT = (RectTransform)canvasGO.transform;
        canvasRT.sizeDelta = new Vector2(900f, 260f);
        canvasRT.localPosition = new Vector3(0f, -0.05f, 0.5f);
        canvasRT.localRotation = Quaternion.identity;
        canvasRT.localScale = Vector3.one * 0.0005f;

        Transform bg = canvasRT.Find("Background");
        if (bg == null)
        {
            var go = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(canvasRT, false);
            bg = go.transform;
        }
        Stretch((RectTransform)bg, 0f);
        Image bgImage = bg.GetComponent<Image>();
        bgImage.color = new Color(0f, 0f, 0f, 0.65f);
        bgImage.raycastTarget = false;

        Transform textT = canvasRT.Find("DoorMessage");
        if (textT == null)
        {
            var go = new GameObject("DoorMessage", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(canvasRT, false);
            textT = go.transform;
        }
        Stretch((RectTransform)textT, 30f);
        var text = textT.GetComponent<TextMeshProUGUI>();
        text.text = "The door is locked.\nYou need the rusty key.";
        text.fontSize = 56f;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.raycastTarget = false;

        canvasGO.SetActive(false); // DoorTrigger turns it on when needed
        return text;
    }

    private static void Stretch(RectTransform rt, float padding)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padding, padding);
        rt.offsetMax = new Vector2(-padding, -padding);
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
    }

    private static GameObject FindOrCreate(string name, out bool created)
    {
        GameObject go = GameObject.Find(name);
        created = go == null;
        if (created) go = new GameObject(name);
        return go;
    }

    private static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }
}

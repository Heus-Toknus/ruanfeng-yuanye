using UnityEngine;

/// <summary>
/// Entry point. Builds the meadow, 小晴, the camera rig, and the on-screen hints.
/// </summary>
public class GameBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoBoot()
    {
        if (FindObjectOfType<GameBootstrap>() != null) return;
        var go = new GameObject("GameBootstrap");
        go.AddComponent<GameBootstrap>();
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 1;
        QualitySettings.shadowDistance = 60f;
        QualitySettings.shadowResolution = ShadowResolution.High;
        QualitySettings.antiAliasing = 4;
        Screen.SetResolution(Mathf.Min(1600, Screen.currentResolution.width), Mathf.Min(900, Screen.currentResolution.height), FullScreenMode.Windowed);

        MeadowWorld.Create(transform);

        float y = MeadowWorld.HeightAt(0f, 0f) + 0.1f;
        var playerGo = new GameObject("Player");
        playerGo.transform.position = new Vector3(0f, y, 0f);
        var xiao = XiaoQingCharacter.Create(playerGo.transform, Vector3.zero);
        // Character is built in local space with feet at y=0.

        var camGo = GameObject.Find("Main Camera");
        Camera cam;
        if (camGo != null)
        {
            cam = camGo.GetComponent<Camera>();
            if (cam == null) cam = camGo.AddComponent<Camera>();
            if (camGo.GetComponent<AudioListener>() == null) camGo.AddComponent<AudioListener>();
        }
        else
        {
            camGo = new GameObject("Main Camera");
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.tag = "MainCamera";
        }

        var controller = playerGo.AddComponent<PlayerController>();
        controller.Setup(xiao, cam);
        GameUI.Create(controller);
    }
}

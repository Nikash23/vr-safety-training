using UnityEngine;
using UnityEngine.Rendering;

public class AlarmAtmosphere : MonoBehaviour
{
    [SerializeField] Light[] normalLights;        // обычный свет комнаты
    [SerializeField] GameObject redRoomLights;    // AlarmRoomLights
    [SerializeField] Color alarmAmbient = new Color(0.5f, 0.02f, 0.02f);
    [SerializeField, Range(0f, 1f)] float dimFactor = 0.1f;

    float[] originalIntensity;
    AmbientMode originalMode;
    Color originalAmbient;

    void Awake()
    {
        originalIntensity = new float[normalLights.Length];
        for (int i = 0; i < normalLights.Length; i++)
            originalIntensity[i] = normalLights[i].intensity;

        originalMode = RenderSettings.ambientMode;
        originalAmbient = RenderSettings.ambientLight;

        if (redRoomLights != null) redRoomLights.SetActive(false);
    }

    public void SetAlarm(bool on)
    {
        for (int i = 0; i < normalLights.Length; i++)
            normalLights[i].intensity = on ? originalIntensity[i] * dimFactor : originalIntensity[i];

        if (redRoomLights != null) redRoomLights.SetActive(on);

        if (on)
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = alarmAmbient;
        }
        else
        {
            RenderSettings.ambientMode = originalMode;
            RenderSettings.ambientLight = originalAmbient;
        }
    }

    void OnDestroy()
    {
        // вернуть настройки при выходе из Play
        RenderSettings.ambientMode = originalMode;
        RenderSettings.ambientLight = originalAmbient;
    }
}
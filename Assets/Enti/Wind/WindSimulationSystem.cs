using UnityEngine;

public class WindSimulationSystem : MonoBehaviour
{
    public Transform brush;
    [Range(0f, 1f)] public float windRadius = 0.24f;
    [Min(0)] public float windEffectTime = 0.44f;
    public float windDirectionRotation = 2f;
    [Range(0f, 2.5f)] public float strength = 0.5f;
    [Range(0f, 1f)] public float interactionStrength = 0.21f;
    [Min(0)] public float windSpeed = 1f;
    [Min(0)] public float turbulence = 1.85f;

    Vector2 noiseOffset;
    Transform lastBrush;
    Vector3 lastPosition;
    float recovery = 1f;

    void Update()
    {
        // Desplazamos el mismo mapa de ruido para toda la hierba.
        float angle = windDirectionRotation / Mathf.Deg2Rad;
        Vector3 direction = Quaternion.Euler(0, -angle, 0) * Vector3.right;
        float tiling = 0.09f * (1f + turbulence);
        Vector2 wind = new Vector2(direction.x, direction.z);
        noiseOffset += wind * windSpeed * tiling * Time.deltaTime;
        noiseOffset.x = Mathf.Repeat(noiseOffset.x, 1f);
        noiseOffset.y = Mathf.Repeat(noiseOffset.y, 1f);

        Shader.SetGlobalVector("_GrassWind", new Vector4(wind.x, wind.y, strength, tiling));
        Shader.SetGlobalVector("_GrassNoiseOffset", noiseOffset);

        // La hierba vuelve a su sitio cuando se para la esfera.
        Vector3 position = brush ? brush.position : Vector3.zero;
        if (!brush || brush != lastBrush)
            recovery = 1f;
        else if (position != lastPosition)
            recovery = 0f;
        else if (windEffectTime > 0f)
            recovery = Mathf.Clamp01(recovery + Time.deltaTime / windEffectTime);
        else
            recovery = 1f;

        float force = windRadius > 0f ? Mathf.Lerp(interactionStrength, 0f, recovery) : 0f;
        Shader.SetGlobalVector("_GrassBrush", new Vector4(position.x, position.z, windRadius, force));
        lastPosition = position;
        lastBrush = brush;
    }

    void OnDisable()
    {
        Shader.SetGlobalVector("_GrassWind", Vector4.zero);
        Shader.SetGlobalVector("_GrassNoiseOffset", Vector4.zero);
        Shader.SetGlobalVector("_GrassBrush", Vector4.zero);
    }
}

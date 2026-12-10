using UnityEngine;
using UnityEngine.Events;

public class Fire : MonoBehaviour
{
    [SerializeField] ParticleSystem[] particles;
    [SerializeField] Light fireLight;
    [SerializeField] float timeToExtinguish = 3f;
    [SerializeField] UnityEvent onExtinguished;

    float health;
    float lightMax;
    float[] baseRates;
    bool isOut;

    public bool IsOut => isOut;

    void Awake()
    {
        health = timeToExtinguish;
        if (fireLight != null) lightMax = fireLight.intensity;

        baseRates = new float[particles.Length];
        for (int i = 0; i < particles.Length; i++)
            baseRates[i] = particles[i].emission.rateOverTime.constant;
    }

    void Update()
    {
        if (isOut || fireLight == null) return;
        float ratio = Mathf.Clamp01(health / timeToExtinguish);
        float flicker = 0.8f + 0.4f * Mathf.PerlinNoise(Time.time * 8f, 0f);
        fireLight.intensity = lightMax * ratio * flicker;
    }

    // Вызывается огнетушителем, пока струя попадает в огонь
    public void Extinguish(float dt)
    {
        if (isOut) return;

        health -= dt;
        float ratio = Mathf.Clamp01(health / timeToExtinguish);

        for (int i = 0; i < particles.Length; i++)
        {
            var em = particles[i].emission;
            em.rateOverTime = baseRates[i] * ratio;
        }

        if (health <= 0f) PutOut();
    }

    void PutOut()
    {
        isOut = true;
        foreach (var ps in particles) ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        if (fireLight != null) fireLight.enabled = false;

        var col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        onExtinguished.Invoke();
        Debug.Log("Fire extinguished");
    }
}
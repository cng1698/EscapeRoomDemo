using UnityEngine;

public class ExplosionParticle : MonoBehaviour
{
    private new ParticleSystem particleSystem;
    static float MIN_DURATION = 0.5f, MAX_DURATION = 2.0f;
    static float MIN_DELAY = 0.0f, MAX_DELAY = 1.0f;
    static float BOUND_LEFT = -280.0f, BOUND_RIGHT = 500.0f, BOUND_TOP = 250.0f, BOUND_BOTTOM = -200.0f;

    void Start()
    {
        particleSystem = GetComponent<ParticleSystem>();
        OnParticleEnd();
    }

    private void OnParticleSystemStopped()
    {
        OnParticleEnd();
    }

    private void OnParticleEnd()
    {
        var main = particleSystem.main;
        float randomDuration = Random.Range(MIN_DURATION, MAX_DURATION);
        float randomDelay = Random.Range(MIN_DELAY, MAX_DELAY);
        Vector3 newPosition = new Vector3(Random.Range(BOUND_LEFT, BOUND_RIGHT), Random.Range(BOUND_BOTTOM, BOUND_TOP), 0);
        Color newColor = new Color(Random.Range(0.0f, 1.0f), Random.Range(0.0f, 1.0f), Random.Range(0.0f, 1.0f));
        particleSystem.Stop();
        main.duration = randomDuration;
        main.startDelay = randomDelay;
        main.startLifetime = randomDuration;
        main.startColor = newColor;
        this.transform.localPosition = newPosition;
        particleSystem.Play();
    }
}
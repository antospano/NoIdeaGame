using UnityEngine;

public class StaleBaguetteManager : MonoBehaviour
{
    [SerializeField] private Throwable throwable;
    [SerializeField] private Color staleColor = Color.paleGreen;
    [SerializeField] private ParticleSystem particleSystem;
    [SerializeField] private float timeToStale = 10f;
    [SerializeField] private float minDamage = 1f;
    private Material material;
    private Color initialColor;
    private ParticleSystem.MainModule main;

    private float timer = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        material = GetComponent<MeshRenderer>().material;
        initialColor = material.color;
        particleSystem.Play();
        main = particleSystem.main;
        main.startColor = new Color(0, 0, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (timer >= 1 || timeToStale <= 0) return;

        material.color = Color.Lerp(initialColor, staleColor, timer);
        timer += Mathf.Clamp01(Time.deltaTime / timeToStale);
        

        if (timer > .5f)
        {
            Debug.Log("Timer" + timer);
            
            main.startColor = new Color(staleColor.r, staleColor.g, staleColor.b, timer / 2);
        }
    }

    public float GetCurrentDamage()
    {
        return Mathf.Lerp(throwable.damage, minDamage, timer);;
    }

    public float GetTimer()
    {
        return timer;
    }

    public void CopyStateFrom(StaleBaguetteManager source)
    {
        timer = source.GetTimer();
    }
}

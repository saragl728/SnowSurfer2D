using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{

    [SerializeField] private ParticleSystem muertiPartic;
    [SerializeField] private AudioClip deadSound;
    AudioSource audioSource;
    bool hasCrashed = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        int layer = LayerMask.NameToLayer("Floor");

        if (other.gameObject.layer == layer)
        {
            Crash();
        }
    }

    public void Crash()
    {
        if (hasCrashed) return;
        hasCrashed = true;
        //partículas
        muertiPartic.Play();

        //sonido de victoria
        audioSource.PlayOneShot(deadSound);

        //Debug.Log("Has palmado");
        Invoke(nameof(RecargaEscena), 1.5f);
    }

    /// <summary>
    /// Recarga la escena tras un retraso
    /// </summary>
    void RecargaEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

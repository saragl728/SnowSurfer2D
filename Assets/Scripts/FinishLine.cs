using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    [SerializeField] private ParticleSystem finisParticles;
    [SerializeField] private AudioClip finishSound;
    AudioSource audioSource;

    //para cuando se llegue a la línea de meta con la bandera
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //Debug.Log("!Has ganado un pin!");
            //efecto partículas
            finisParticles.Play();
            //sonido de victoria
            audioSource.PlayOneShot(finishSound);

            //espera 1,5 segundos para ir al siguiente nivel
            Invoke(nameof(NextLevel), 1.5f);
        }
    }

    /// <summary>
    /// Ve al siguiente nivel
    /// </summary>
    void NextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1);
    }

    /// <summary>
    /// Recarga la escena tras un retraso
    /// </summary>
    void RecargaEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

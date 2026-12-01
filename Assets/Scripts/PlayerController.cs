using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerControler : MonoBehaviour
{
    /// <summary>
    /// rotación que se aplica
    /// </summary>
    const float TORQUE = 5f;
    /// <summary>
    /// rotación máxima
    /// </summary>
    const float TORQUE_MAX = 500f;

    /// <summary>
    /// para multiplicar la puntuación que se obtiene
    /// </summary>
    const int MULTIPLICA_SCORE = 100;

    #region SerializeFields
    [Header("Player Movement Settings")]
    [SerializeField] private float boostMulti = 20f;   //multiplicador de velocidad
    [SerializeField] private float baseSpd = 12f;   //velocidad base
    [SerializeField] private float fuerzaSalto = 5f;   //para los saltos
    [Header("Score Manager")]
    [SerializeField] private ScoreManager scoreManager;
    [Header("Pause Menu")]
    [SerializeField] private GameObject pauseMenuPanel;
    #endregion

    #region VariablesOcultas
    InputAction moveAction;
    InputAction jumpAction;
    bool isGrounded = true;
    Vector2 moveValue;
    Rigidbody2D rb;
    SurfaceEffector2D surfaceEfector2d;

    int contadorVueltas;
    float totalRotation;
    float previousRotation;
    int record; //se usará para el record actual

    /// <summary>
    /// dice si el juego está pausado o no
    /// </summary>
    private bool isPaused = false;
    #endregion

    #region Funciones
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isPaused = false;
        Time.timeScale = 1f;
        //pone el sprite del personaje seleccionado
        int selectedCharacter = PlayerPrefs.GetInt("SelectedCharacter", 0);
        transform.GetChild(0).GetChild(selectedCharacter).gameObject.SetActive(true);

        //pone el record
        record = PlayerPrefs.GetInt("HighScore", 0);

        //movimiento
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        rb = GetComponent<Rigidbody2D>();
        surfaceEfector2d = FindAnyObjectByType<SurfaceEffector2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //comprueba si le has dado al escape
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        RotarJugador();
        ImpulsarJugador();
        CalculateFlips();
        Saltar();
    }

    void TogglePause()
    {
        isPaused = !isPaused;
        pauseMenuPanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    void RotarJugador()
    {
        moveValue = moveAction.ReadValue<Vector2>();
        if (moveValue.x > 0)
        {
            rb.AddTorque(-TORQUE);
            if (rb.angularVelocity < -TORQUE_MAX)
            {
                rb.angularVelocity = -TORQUE_MAX;
            }
        }
        else if (moveValue.x < 0)
        {
            rb.AddTorque(TORQUE);
            if (rb.angularVelocity > TORQUE_MAX)
            {
                rb.angularVelocity = TORQUE_MAX;
            }
        }
    }

    /// <summary>
    /// Acelera al jugador si le da a la tecla de arriba. reinicia la velocidad si le da a abajo
    /// </summary>
    void ImpulsarJugador()
    {
        if (moveValue.y > 0)
        {
            surfaceEfector2d.speed = boostMulti;
        }
        else
        {
            surfaceEfector2d.speed = baseSpd;
        }
    }

    void Saltar()
    {
        if (isPaused || !isGrounded) return;
        bool jumpPressed = jumpAction != null ? jumpAction.WasPressedThisFrame() : Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        if (jumpPressed)
        {
            rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
            isGrounded = false;
        }
    }


    /// <summary>
    /// Método para las volteretas
    /// </summary>
    void CalculateFlips()
    {
        float currentRotation = transform.rotation.eulerAngles.z;   //rotación actual
        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);
        if (Mathf.Abs(totalRotation) >= 340f)
        {
            contadorVueltas++;
            totalRotation = 0;
            //actualización del record
            if (contadorVueltas * MULTIPLICA_SCORE >= record)
            {
                record = contadorVueltas * MULTIPLICA_SCORE;
                PlayerPrefs.SetInt("HighScore", record);
            }
            scoreManager.UpdateScore(contadorVueltas * MULTIPLICA_SCORE);    //actualizo la puntuación en función del nº de vueltas
        }
        previousRotation = currentRotation;

    }
    #endregion
}

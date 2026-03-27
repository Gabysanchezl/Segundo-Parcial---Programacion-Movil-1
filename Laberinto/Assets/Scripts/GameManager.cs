// ==========================================================
// GameManager.cs
// Controla el estado del juego, UI y temporizador
// ==========================================================

using UnityEngine;
using TMPro;
using System.Threading;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public GameObject youWinText;
    public TextMeshProUGUI timerText;
    public GameObject startButton;
    public GameObject restartButton;
    public TMP_InputField nombreInput; // nuevo campo

    float tiempo = 0f;
    bool juegoTerminado = false;
    bool juegoIniciado = false; // nuevo flag


    void OnEnable()
    {
        EventosJuego.OnVictoria += Victoria;
    }

    void OnDisable()
    {
        EventosJuego.OnVictoria -= Victoria;
    }


    void Start()
    {
        DatabaseManager db = new DatabaseManager();
        db.InitializeDatabase();

        Time.timeScale = 0; // juego pausado al inicio
        youWinText.SetActive(false);
        restartButton.SetActive(false);
    }

    public void ComenzarJuego()
    {
        // Guardamos el nombre
        if (!string.IsNullOrEmpty(nombreInput.text))
        {
            JugadorInfo.Instance.playerName = nombreInput.text;
        }

        startButton.SetActive(false); // oculta el botón
        nombreInput.gameObject.SetActive(false); // oculta el input
        juegoIniciado = true;   // ahora sí empieza
        Time.timeScale = 1; // empieza el juego
    }


    void Update()
    {
        if (juegoIniciado && !juegoTerminado)
        {
            tiempo += Time.deltaTime;
            timerText.text = "TIME: " + tiempo.ToString("F2");
        }
    }

    public void ReiniciarJuego()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Victoria() //Eventos que se dispara al ganar
    {
        restartButton.SetActive(true);

        juegoTerminado = true;

        Debug.Log("GANASTE EL LABERINTO 🎉");

        youWinText.SetActive(true);

        timerText.text = "FINAL TIME: " + tiempo.ToString("F2");

        Time.timeScale = 0;


Thread saveThread = new Thread(() =>  //courutina
{
    DatabaseManager db = new DatabaseManager();

    ScoreData score = new ScoreData
    {
        PlayerName = JugadorInfo.Instance.playerName,
        Time = tiempo,
        Date = System.DateTime.Now.ToString()
    };

    db.SaveScore(score);
});

saveThread.Start();
    }

}

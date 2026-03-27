// ===========================================
// JugadorInfo.cs
// Mantiene info global del jugador
// ===========================================
using UnityEngine;

public class JugadorInfo : MonoBehaviour
{
    public static JugadorInfo Instance;

    public string playerName = "Jugador";

    void Awake()
    {
        // Singleton para que exista solo uno
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // persiste entre escenas
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
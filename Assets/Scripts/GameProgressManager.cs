using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Guarda en qué acto quedó el jugador y qué actos ya desbloqueó
/// (llegó a jugarlos al menos una vez). Es un singleton persistente,
/// accesible desde cualquier script con GameProgressManager.Instance.
///
/// Usa PlayerPrefs (clave/valor simple, sin JSON ni archivos propios),
/// que en builds de WebGL Unity guarda automáticamente en el IndexedDB
/// del navegador. Por eso sobrevive a un F5 / recarga de la página,
/// pero sigue siendo "local": no hay servidor ni archivo de por medio.
/// </summary>
public class GameProgressManager : MonoBehaviour
{
    // --- Singleton con auto-creación: no hace falta ponerlo a mano ---
    // --- en ninguna escena, el primero que lo use lo crea solo.    ---
    private static GameProgressManager _instance;
    public static GameProgressManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<GameProgressManager>();
                if (_instance == null)
                {
                    var go = new GameObject(nameof(GameProgressManager));
                    _instance = go.AddComponent<GameProgressManager>();
                }
            }
            return _instance;
        }
    }

    private const string CURRENT_ACT_KEY = "GP_CurrentAct";
    private const string ACT_UNLOCKED_KEY = "GP_MaxActUnlocked";

    /// <summary>Acto en el que está parado el jugador ahora mismo.</summary>
    public int currentAct { get; private set; } = 1;

    /// <summary>Acto más alto al que ya llegó (define qué se puede elegir en el menú).</summary>
    public int actUnlocked { get; private set; } = 0;


    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ---------------- Carga / guardado interno ----------------


    public void SaveProgress(int actualAct)
    {
        currentAct = actualAct;
        if (actualAct > actUnlocked)
            actUnlocked = actualAct;
    }
    public int GetActUnlocked() => actUnlocked;
    public int GetCurrentAct() => currentAct;
}

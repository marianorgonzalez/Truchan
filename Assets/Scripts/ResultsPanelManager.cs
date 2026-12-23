// ResultsPanelManager.cs
// --------------------------------------------------------------
// Gestiona el panel de resultados al finalizar un nivel de un
// juego de ritmo: recopila las estadísticas de la partida,
// calcula el porcentaje de aciertos y la nota de desempeño
// (S/A/B/C, con rangos editables desde el Inspector) y muestra
// el panel (con animación opcional). Todo vive en memoria durante
// la sesión de juego: no se guarda nada en disco ni en ningún
// almacenamiento externo.
//
// Este script asume que usas TextMeshPro para los textos de UI.
// Si no lo tienes instalado, reemplaza "TMP_Text" por
// "UnityEngine.UI.Text" y quita el "using TMPro;".
// --------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Representa un rango de porcentaje y la letra de desempeño asociada.
/// Se edita libremente desde el Inspector: puedes cambiar los
/// porcentajes mínimos, las letras, los colores, o añadir/quitar
/// categorías (por ejemplo, agregar una "SS" por encima de la "S").
/// </summary>
[System.Serializable]
public class GradeThreshold
{
    public string letter = "A";

    [Range(0f, 100f)]
    [Tooltip("Porcentaje mínimo de aciertos para obtener esta letra.")]
    public float minPercentage = 90f;

    [Tooltip("Color opcional para resaltar la letra en la UI.")]
    public Color color = Color.white;
}

/// <summary>
/// Estadísticas completas de una partida/nivel, listas para
/// mostrarse en pantalla. Vive solo en memoria durante la sesión.
/// </summary>
[System.Serializable]
public class LevelResultsData
{
    public string levelName;

    public int totalNotes;      // Total de notas/botones que había en el nivel
    public int correctHits;     // Botones pulsados correctamente
    public int wrongHits;       // Botones erróneos pulsados
    public int missedNotes;     // Notas no pulsadas a tiempo (opcional, no pedido pero útil)

    public int totalWaves;                           // Total de oleadas del nivel
    public int correctWaves;
    public int failedWaves;  // Índices de las oleadas falladas

    public float accuracyPercentage; // Porcentaje de aciertos final
    public string grade;             // Letra de desempeño calculada

    // Propiedad de conveniencia: se recalcula al vuelo, no es un dato aparte.
    public int TotalButtonsPressed => correctHits + wrongHits;
}

/// <summary>
/// Script principal: gestiona el seguimiento de la partida en curso
/// y la UI del panel de resultados. Todos los datos quedan
/// disponibles en runtime (propiedad LastResult y evento
/// OnResultsShown); nada se guarda en disco.
///
/// Flujo de uso típico desde tu controlador de gameplay:
///
///   resultsManager.StartLevel("Nivel 1", totalNotas, totalOleadas);
///   // ... durante la partida ...
///   resultsManager.RegisterCorrectHit();
///   resultsManager.RegisterWrongHit();
///   resultsManager.RegisterFailedWave(indiceDeOleada);
///   // ... al terminar el nivel ...
///   resultsManager.CompleteLevel();
/// </summary>
public class ResultsPanelManager : MonoBehaviour
{
    [Header("Panel y animación")]
    [SerializeField] private GameObject resultsPanel;
    [Tooltip("Opcional. Si lo asignas, se disparará un Trigger al mostrar el panel.")]
    [SerializeField] private Animator panelAnimator;
    [SerializeField] private string showTriggerName = "Show";
    [Tooltip("Opcional. Si no usas Animator, se puede hacer un fade-in simple con un CanvasGroup.")]
    [SerializeField] private CanvasGroup panelCanvasGroup;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Audio (opcional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip victoryClip;

    [Header("Textos de la UI")]
    [SerializeField] private TMP_Text levelNameText;
    [SerializeField] private TMP_Text buttonsPressedText;
    [SerializeField] private TMP_Text wrongHitsText;
    [SerializeField] private TMP_Text failedWavesText;
    [SerializeField] private TMP_Text correctWavesText;
    [SerializeField] private TMP_Text missButtonsText;
    [SerializeField] private TMP_Text accuracyText;
    [SerializeField] private TMP_Text gradeText;
    [Tooltip("Opcional. Se colorea según el color definido en el rango de la nota obtenida.")]
    [SerializeField] private Image gradeBackground;

    [Header("Rangos de nota (editables)")]
    [SerializeField]
    private List<GradeThreshold> gradeThresholds = new List<GradeThreshold>
    {
        new GradeThreshold { letter = "S", minPercentage = 100f, color = new Color(1f, 0.85f, 0.2f) },
        new GradeThreshold { letter = "A", minPercentage = 90f,  color = new Color(0.3f, 0.9f, 0.3f) },
        new GradeThreshold { letter = "B", minPercentage = 75f,  color = new Color(0.3f, 0.6f, 1f) },
        new GradeThreshold { letter = "C", minPercentage = 0f,   color = new Color(0.8f, 0.3f, 0.3f) },
    };

    /// <summary>Se dispara justo después de mostrar el panel, con los datos finales.</summary>
    public event Action<LevelResultsData> OnResultsShown;

    /// <summary>Datos del último resultado calculado, disponibles en runtime para cualquier otro script.</summary>
    public LevelResultsData LastResult { get; private set; }

    // --- Estado de la partida en curso ---
    private string currentLevelName;
    private int currentTotalNotes;
    private int currentCorrectHits;
    private int currentWrongHits;

    private int currentTotalWaves;
    private int currentFailedWaves;
    private int currentCorrectWaves;

    private int currentMissedNotes;

    private void Awake()
    {
        if (resultsPanel != null)
            resultsPanel.SetActive(false);
    }

    // ------------------------------------------------------------
    // API pública para usar desde el controlador del gameplay
    // ------------------------------------------------------------

    /// <summary>Llamar al empezar el nivel, para reiniciar el conteo.</summary>
    ///
    public void ResetResultsData()
    {
        panelAnimator.Rebind();

        currentTotalNotes = 0;
        currentCorrectHits = 0;
        currentWrongHits = 0;

        currentTotalWaves = 0;
        currentFailedWaves = 0;
        currentCorrectWaves = 0;

        currentMissedNotes = 0;
        if (resultsPanel != null)
            resultsPanel.SetActive(false);
    }
    public void RegisterLevelName(string lv) => currentLevelName = lv;

    public void RegisterAddCorrectHit()
    {
        currentCorrectHits++;
        currentTotalNotes++;
    }

    public void RegisterAddWrongHit()
    {
        currentWrongHits++;
        currentTotalNotes++;
    }

    /// <summary>Marca una oleada como fallada. No se duplica si se llama varias veces con el mismo índice.</summary>
    public void RegisterAddFailedWave()
    {
        currentFailedWaves++;
        currentTotalWaves++;
    }
    internal void RegisterAddCorrectWave()
    {
        currentTotalWaves++;
        currentCorrectWaves++;
    }

    /// <summary>Opcional: para notas que simplemente no se pulsaron a tiempo (ni bien ni mal).</summary>
    public void RegisterAddMissedNote()
    {
        currentMissedNotes++;
        currentTotalNotes++;
    }

    /// <summary>
    /// Llamar cuando el nivel termina (se supere o no). Calcula el
    /// porcentaje y la nota, y muestra el panel. El resultado queda
    /// disponible en runtime a través de <c>LastResult</c>.
    /// </summary>
    public void CompleteLevel()
    {
        float accuracy = currentTotalNotes > 0
            ? (float)currentCorrectHits / currentTotalNotes * 100f
            : 0f;

        LevelResultsData data = new LevelResultsData
        {
            levelName = currentLevelName,
            totalNotes = currentTotalNotes,
            correctHits = currentCorrectHits,
            wrongHits = currentWrongHits,
            missedNotes = currentMissedNotes,
            totalWaves = currentTotalWaves,
            failedWaves = currentFailedWaves,
            accuracyPercentage = accuracy,
            correctWaves = currentCorrectWaves
        };
        data.grade = CalculateGrade(accuracy);

        LastResult = data;
        ShowResultsPanel(data);
    }

    // ------------------------------------------------------------
    // Cálculo de la nota
    // ------------------------------------------------------------

    private string CalculateGrade(float percentage)
    {
        if (gradeThresholds == null || gradeThresholds.Count == 0)
            return "-";

        // Se ordena una copia de mayor a menor umbral, así cualquier
        // orden en el que estén en el Inspector funciona igual.
        List<GradeThreshold> sorted = new List<GradeThreshold>(gradeThresholds);
        sorted.Sort((a, b) => b.minPercentage.CompareTo(a.minPercentage));

        foreach (GradeThreshold threshold in sorted)
        {
            if (percentage >= threshold.minPercentage)
                return threshold.letter;
        }

        return sorted[sorted.Count - 1].letter;
    }

    // ------------------------------------------------------------
    // UI
    // ------------------------------------------------------------

    private void ShowResultsPanel(LevelResultsData data)
    {
        if (resultsPanel != null)
            resultsPanel.SetActive(true);

        levelNameText.text = data.levelName;

        correctWavesText.text = data.correctWaves.ToString();
        failedWavesText.text = data.failedWaves.ToString();

        buttonsPressedText.text = data.correctHits.ToString();
        wrongHitsText.text = data.wrongHits.ToString();
        missButtonsText.text = data.missedNotes.ToString();
        accuracyText.text = $"{data.accuracyPercentage.ToString("F0")}%";
        gradeText.text = data.grade;

        GradeThreshold matchedThreshold = gradeThresholds.Find(t => t.letter == data.grade);
        if (gradeBackground != null && matchedThreshold != null)
            gradeBackground.color = matchedThreshold.color;

        PlayShowAnimation();

        if (audioSource != null && victoryClip != null)
            audioSource.PlayOneShot(victoryClip);

        OnResultsShown?.Invoke(data);
    }

    private void PlayShowAnimation()
    {
        if (panelAnimator != null && !string.IsNullOrEmpty(showTriggerName))
        {
            panelAnimator.SetTrigger(showTriggerName);
        }
        else if (panelCanvasGroup != null)
        {
            StopAllCoroutines();
            StartCoroutine(FadeInPanel());
        }
    }

    private IEnumerator FadeInPanel()
    {
        panelCanvasGroup.alpha = 0f;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            panelCanvasGroup.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        panelCanvasGroup.alpha = 1f;
    }

    /// <summary>Útil para enganchar el botón "Continuar" del propio panel.</summary>
    public void HideResultsPanel()
    {
        if (resultsPanel != null)
            resultsPanel.SetActive(false);
    }

}

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameDirector : MonoBehaviour
{
    [SerializeField] LevelData[] levels;
    [SerializeField] GameObject truchanContainer;
    [SerializeField] ButtonDestroyer buttonDestroyer;
    [SerializeField] WaveSpawner waveSpawner;
    [SerializeField] TutorialManager tutorialManager;
    [SerializeField] AudioManager audioManager;
    [SerializeField] float waitBeforeFirstWave = 3f;
    [SerializeField] AudioClip winMusic;
    [SerializeField] AudioClip loseMusic;
    [SerializeField] AudioClip winSfx;
    [SerializeField] AudioClip loseSfx;
    [SerializeField] LevelTransitions transitions;
    [SerializeField] float timeBetweenLevels = 1.5f;
    [SerializeField] PlayerHealth health;
    bool levelFinished = false;
    bool playerDied = false;
    bool pressContinue = false;
    [SerializeField] TextMeshProUGUI textTittle;
    [SerializeField] Animator animTittle;
    [SerializeField] ResultsPanelManager resultPanel;

    private void Awake()
    {
        transitions.MakeOverlayOpaque();
        buttonDestroyer.enabled = false;
    }
    private void Start()
    {
        var currentLevelIndex = GameProgressManager.Instance.GetCurrentAct();
        currentLevelIndex = Mathf.Clamp(currentLevelIndex, 1, levels.Length);
        currentLevelIndex--;
        var level = levels[currentLevelIndex];
        StartCoroutine(ExecuteLevel(level));
    }

    IEnumerator ExecuteLevel(LevelData level)
    {
        GameProgressManager.Instance.SaveProgress(level.actNumber);
        resultPanel.ResetResultsData();
        textTittle.text = level.actTittle;
        resultPanel.RegisterLevelName(level.actTittle);
        levelFinished = playerDied = false;
        pressContinue = false;
        health.RestoreAllHealth();
        // Preparacion de objetos del nivel
        if (truchanContainer.transform.childCount > 0)
            Destroy(truchanContainer.transform.GetChild(0).gameObject);
        var truchanPrefab = Instantiate(level.truchanPrefab, truchanContainer.transform);
        var truchanAnimator = truchanPrefab.GetComponent<Animator>();
        //UnityAction resetAction = () => truchanAnimator.SetTrigger("reset");
        //waveSpawner.OnWaveFinished.AddListener(resetAction);
        waveSpawner.OnWaveCollectionFinished.AddListener(OnLevelFinished);

        // transicion y empieza nivel
        yield return StartCoroutine(transitions.TransitionIn());
        truchanAnimator.SetBool("start", true);
        audioManager.PlayMusic(level.music);
        yield return new WaitForSeconds(waitBeforeFirstWave);

        buttonDestroyer.enabled = true;

        // tutorial (si el nivel tiene uno): equivocarse no hace daño hasta completarlo
        if (level.tutorial != null && level.tutorial.TutorialButton != null)
        {
            buttonDestroyer.disableWrongButtonDamage = true;
            yield return StartCoroutine(tutorialManager.RunTutorial(level.tutorial));
        }
        buttonDestroyer.disableWrongButtonDamage = false;

        var spawner = StartCoroutine(waveSpawner.SpawnWaveCollection(level.waves));
        // esperamos a que el jugador gane o pierda
        yield return new WaitUntil(() => levelFinished || playerDied);
        // limpieza
        waveSpawner.OnWaveCollectionFinished.RemoveListener(OnLevelFinished);
        buttonDestroyer.enabled = false;
        audioManager.StopAllMusic();
        resultPanel.CompleteLevel();
        StopCoroutine(spawner);
        yield return new WaitUntil(() => pressContinue);
        //waveSpawner.OnWaveFinished.RemoveListener(resetAction);
        if (levelFinished)
        {
            truchanAnimator.SetTrigger("win");
            audioManager.PlayMusic(winMusic, false);
            audioManager.PlaySFX(winSfx);
            yield return new WaitForSeconds(winMusic.length);
            yield return StartCoroutine(transitions.TransitionOut());
            yield return new WaitForSeconds(timeBetweenLevels);
            if (level.nextLevel == null)
            {
                SceneManager.LoadScene("FinalBueno");
            }
            else
            {
                animTittle.Rebind();
                StartCoroutine(ExecuteLevel(level.nextLevel));
            }
        }
        else if (playerDied)
        {
            truchanAnimator.SetTrigger("lose");
            buttonDestroyer.enabled = false;
            waveSpawner.StopAllCoroutines();
            waveSpawner.enabled = false;
            foreach (var button in Utilities.GetAllButtons())
            {
                Destroy(button.gameObject);
            }
            audioManager.PlayMusic(loseMusic, false);
            audioManager.PlaySFX(loseSfx);
            yield return new WaitForSeconds(loseMusic.length);
            yield return StartCoroutine(transitions.TransitionOut());
            SceneManager.LoadScene("FinalMalo");
        }

    }
    public void OnPlayerDeath() => playerDied = true;
    public void OnLevelFinished() => levelFinished = true;
    public void OnPressContinue() => pressContinue = true;
}

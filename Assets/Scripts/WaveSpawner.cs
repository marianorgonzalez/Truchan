using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] ButtonSpawner buttonSpawner;
    [SerializeField] public UnityEvent OnWaveFinished;
    [SerializeField] public UnityEvent OnWaveCollectionFinished;
    List<TruchanButton> currentWaveButtons = new();
    [SerializeField] TruchanButton normalRandomButton;
    [SerializeField] TruchanButton holdRandomButton;
    [SerializeField] TruchanButton quickRandomButton;
    [SerializeField] int damageToNotPressAllButtons = 12;
    [SerializeField] AudioManager audioService;
    [SerializeField] AudioClip wrongButtonPressedClip;
    [SerializeField] ResultsPanelManager resultPanel;

    public IEnumerator SpawnWaveCollection(ButtonWaveCollection waveCollection)
    {
        for (int i = 0; i < waveCollection.waves.Count; i++)
        {
            var wave = waveCollection.waves[i];
            SpawnButtonWave(wave);

            // Espera hasta que se presionen todos los botones O se agote el tiempo (lo que pase primero)
            float elapsed = 0f;
            while (elapsed < wave.timeToPressAllButtons && currentWaveButtons.Any())
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            // Si acá todavía quedan botones, es porque se acabó el tiempo (no porque los presionó todos)
            if (currentWaveButtons.Any())
            {
                Utilities.DealDamageToPlayer(damageToNotPressAllButtons);
                audioService.PlaySFX(wrongButtonPressedClip);

                foreach (var btn in currentWaveButtons)
                {
                    if (btn != null)
                    {
                        resultPanel.RegisterAddWrongHit();
                        Destroy(btn.gameObject);
                    }
                }

                resultPanel.RegisterAddFailedWave();
                i--; // repite la misma wave
                yield return new WaitForSeconds(wave.timeUntilNextWave);
            }
            else if (i != waveCollection.waves.Count - 1)
            {

                resultPanel.RegisterAddCorrectWave();
                OnWaveFinished?.Invoke();
                yield return new WaitForSeconds(wave.timeUntilNextWave);
            }
        }

        OnWaveCollectionFinished?.Invoke();
    }

    private void SpawnButtonWave(ButtonWave buttonWave)
    {
        currentWaveButtons = new();
        int totalButtons =
            buttonWave.normalRandomButtons +
            buttonWave.holdRandomButtons +
            buttonWave.quickRandomButtons;
        var keys = new Queue<KeyCode>(buttonSpawner.GetRandomKeys(totalButtons));

        SpawnButtonsOfType(normalRandomButton, buttonWave.normalRandomButtons, keys, buttonWave.timeToPressAllButtons);
        SpawnButtonsOfType(holdRandomButton, buttonWave.holdRandomButtons, keys, buttonWave.timeToPressAllButtons);
        SpawnButtonsOfType(quickRandomButton, buttonWave.quickRandomButtons, keys, buttonWave.timeToPressAllButtons);
    }

    private void SpawnButtonsOfType(TruchanButton prefab, int amount, Queue<KeyCode> keys, float duration)
    {
        // Si no alcanzan las letras (más de 26 botones), ButtonSpawner ya avisó con un error
        for (int i = 0; i < amount && keys.Count > 0; i++)
        {
            var button = buttonSpawner.SpawnButton(prefab, keys.Dequeue(), duration);
            currentWaveButtons.Add(button);
            button.OnButtonDestroyed.AddListener(OnButtonDestroyed);
        }
    }

    private void OnButtonDestroyed(TruchanButton button)
    {
        currentWaveButtons.Remove(button);
        resultPanel.RegisterAddCorrectHit();
    }
}

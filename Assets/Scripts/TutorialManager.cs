using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;
using UnityEngine.UI;
// Tutorial de un solo botón, sin tiempo límite, que se repite hasta que el jugador lo completa.
// GameDirector se encarga de desactivar el daño por tecla equivocada mientras dura.
public class TutorialManager : MonoBehaviour
{
    [SerializeField] ButtonSpawner buttonSpawner;
    [SerializeField] float delayAfterTutorial = 0.5f;
    [SerializeField] UnityEvent OnTutorialCompleted;
    [SerializeField] Image blackOverlay;
    [SerializeField] float blackOverlayFadeInTime;
    [SerializeField] float blackOverlayAlpha;
    public IEnumerator RunTutorial(TutorialData tutorial)
    {
        blackOverlay.gameObject.SetActive(true);
        blackOverlay.color = new Color(blackOverlay.color.r, blackOverlay.color.g, blackOverlay.color.b, 0);
        blackOverlay.DOFade(blackOverlayAlpha, blackOverlayFadeInTime)
            .SetLink(blackOverlay.gameObject);
        bool buttonCompleted = false;
        var key = buttonSpawner.GetRandomKeys(1)[0];
        var button = buttonSpawner.SpawnButton(tutorial.TutorialButton, key, float.PositiveInfinity);
        button.OnButtonDestroyed.AddListener(_ => buttonCompleted = true);

        yield return new WaitUntil(() => buttonCompleted);

        OnTutorialCompleted?.Invoke();
        blackOverlay.DOFade(0, delayAfterTutorial)
            .SetLink(blackOverlay.gameObject)
            .OnComplete(() => blackOverlay.gameObject.SetActive(false));
        yield return new WaitForSeconds(delayAfterTutorial);
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Tutorial de un solo botón, sin tiempo límite, que se repite hasta que el jugador lo completa.
// GameDirector se encarga de desactivar el daño por tecla equivocada mientras dura.
public class TutorialManager : MonoBehaviour
{
    [SerializeField] ButtonSpawner buttonSpawner;
    [SerializeField] float delayAfterTutorial = 0.5f;
    [SerializeField] UnityEvent OnTutorialCompleted;

    public IEnumerator RunTutorial(TutorialData tutorial)
    {
        bool buttonCompleted = false;
        var key = buttonSpawner.GetRandomKeys(1)[0];
        var button = buttonSpawner.SpawnButton(tutorial.TutorialButton, key, float.PositiveInfinity);
        button.OnButtonDestroyed.AddListener(_ => buttonCompleted = true);

        yield return new WaitUntil(() => buttonCompleted);

        OnTutorialCompleted?.Invoke();
        yield return new WaitForSeconds(delayAfterTutorial);
    }
}

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Instancia botones en posiciones aleatorias dentro de las zonas de spawneo.
// Lo usan WaveSpawner (oleadas) y TutorialManager (tutorial).
public class ButtonSpawner : MonoBehaviour
{
    [SerializeField] List<BoxCollider2D> buttonSpawnZones;
    [SerializeField] AudioManager audioManager;
    [SerializeField] int maxPlacementAttempts = 15;

    static readonly KeyCode[] letters =
    {
        KeyCode.Q, KeyCode.W, KeyCode.E, KeyCode.R, KeyCode.T, KeyCode.Y, KeyCode.U, KeyCode.I, KeyCode.O, KeyCode.P,
        KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.F, KeyCode.G, KeyCode.H, KeyCode.J, KeyCode.K, KeyCode.L,
        KeyCode.Z, KeyCode.X, KeyCode.C, KeyCode.V, KeyCode.B, KeyCode.N, KeyCode.M
    };

    // Devuelve 'count' letras distintas en orden aleatorio
    public List<KeyCode> GetRandomKeys(int count)
    {
        if (count > letters.Length)
        {
            Debug.LogError($"Se pidieron {count} teclas, pero solo hay {letters.Length} letras disponibles");
            count = letters.Length;
        }
        return letters.OrderBy(_ => Random.value).Take(count).ToList();
    }

    public TruchanButton SpawnButton(TruchanButton buttonPrefab, KeyCode key, float duration)
    {
        var spawnedButton = Instantiate(buttonPrefab);
        spawnedButton.duration = duration;
        spawnedButton.RandomLetter(key);

        // Siempre se elige una posición aleatoria; se reintenta mientras se superponga con otro botón
        int attempts = 0;
        bool overlapping;
        do
        {
            var zone = buttonSpawnZones[Random.Range(0, buttonSpawnZones.Count)];
            spawnedButton.transform.position = GetRandomPositionInBounds(zone.bounds);
            attempts++;
            overlapping = IsButtonOverlappingOtherButtons(spawnedButton);
        } while (overlapping && attempts < maxPlacementAttempts);

        if (overlapping)
            Debug.LogWarning("Iterations exceeded when spawning button");

        spawnedButton.OnButtonDestroyed.AddListener(OnButtonDestroyed);
        return spawnedButton;
    }

    private void OnButtonDestroyed(TruchanButton button)
    {
        audioManager.PlaySFX(button.buttonDestroyedSound);
    }

    private bool IsButtonOverlappingOtherButtons(TruchanButton button)
    {
        var sprite = button.GetComponent<SpriteRenderer>();
        var buttonsInScene = Object.FindObjectsByType<TruchanButton>(FindObjectsSortMode.None).Where(x => x != button);
        foreach (var buttonInScene in buttonsInScene)
        {
            var buttonInSceneSprite = buttonInScene.GetComponent<SpriteRenderer>();
            if (sprite.bounds.Intersects(buttonInSceneSprite.bounds))
                return true;
        }
        return false;
    }

    private Vector3 GetRandomPositionInBounds(Bounds bounds)
    {
        return new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y),
            Random.Range(bounds.min.z, bounds.max.z)
        );
    }
}

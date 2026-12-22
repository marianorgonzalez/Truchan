using System;
using UnityEngine;

[Serializable]
public class ButtonWave
{
    [Header("Botones")]
    public int normalRandomButtons;
    public int holdRandomButtons;
    public int quickRandomButtons;

    [Header("Tiempos")]
    public float timeToPressAllButtons = 0;
    public float timeUntilNextWave = 0;
}

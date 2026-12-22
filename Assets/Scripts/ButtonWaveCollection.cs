using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ButtonWaveCollection", menuName = "Scriptable Objects/ButtonWaveCollection")]
public class ButtonWaveCollection : ScriptableObject
{
    public List<ButtonWave> waves;
}

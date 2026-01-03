using System;
using UnityEngine;

[Serializable]
public class SettingsData
{
    public bool showFPSCounter;

    public SettingsData()
    {
        showFPSCounter = false;
    }
}

using System;
using UnityEngine;

[Serializable]
public class ScoreData
{
    public float gameTime;
    public int playerDeathCount;

    public ScoreData(float gametime ,int death)
    {
        this.gameTime = gametime;
        this.playerDeathCount = death;
    }
}

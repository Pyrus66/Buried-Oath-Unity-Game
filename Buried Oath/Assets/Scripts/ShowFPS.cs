using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShowFPS : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI FPSCounter;
    public float deltaTime;

    void Start()
    {
        
    }
    void Update()
    {
        deltaTime += (Time.deltaTime - deltaTime) * 0.1f;
        float fps = 1.0f / deltaTime;
        FPSCounter.text = Mathf.Floor(fps).ToString()+" FPS";
    }
}

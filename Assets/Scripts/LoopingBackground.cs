using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoopingBackground : MonoBehaviour
{
    public float backgroundSpeed;
    public Renderer backgroundRenderer;

    // Start is called before the first frame update
    void Start()
    {
        // Optional: any initialization can go here.
    }

    // Update is called once per frame
    void Update()
    {
        // Moves the texture offset of the background material to create a scrolling effect
        backgroundRenderer.material.mainTextureOffset += new Vector2(backgroundSpeed * Time.deltaTime, 0f);
    }
}
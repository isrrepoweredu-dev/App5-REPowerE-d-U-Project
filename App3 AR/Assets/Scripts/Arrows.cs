using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Arrows : MonoBehaviour
{
    public float speed = 1f;          // scroll speed
    public int verticalRepeats = 3;   // how many arrows stacked vertically

    private Renderer rend;
    private Vector2 offset;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        // 1 arrow across (X), N arrows vertically (Y)
        rend.material.mainTextureScale = new Vector2(1f, verticalRepeats);
    }

    void Update()
    {
        // scroll upwards along Y axis
        offset.y -= speed * Time.deltaTime;
        rend.material.mainTextureOffset = offset;
    }
}

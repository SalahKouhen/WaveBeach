// Based on code by AlanZucconi.com: http://www.alanzucconi.com/?p=4539
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

[ExecuteInEditMode]
public class ApplyShaderWave : MonoBehaviour
{
    public Material material;
    private RenderTexture texture;
    private RenderTexture buffer;
    private RenderTexture previousState;

    public Texture initialTexture; // first texture

    public Slider dimSlider;
    private int nx;
    private Material displayMaterial;

    void Start()
    {
        dimSlider.onValueChanged.AddListener(delegate { ResizeTexture(); });
        nx = (int)dimSlider.value;

        texture = new RenderTexture(nx, nx, 0);
        texture.Create();
        displayMaterial = GetComponent<Renderer>().material;
        displayMaterial.mainTexture = texture;
        //Graphics.Blit(initialTexture, texture);
        buffer = new RenderTexture(texture.width, texture.height, texture.depth, texture.format);
        previousState = new RenderTexture(texture.width, texture.height, texture.depth, texture.format);
    }

    // Postprocess the image
    public void UpdateTexture()
    {
        Graphics.Blit(texture, buffer, material);
        Graphics.Blit(texture, previousState);
        Graphics.Blit(buffer, texture);

        material.SetTexture("_PreviousTex", previousState);
    }

    // Updates regularly
    private float lastUpdateTime = 0;
    public float updateInterval = 0.1f; // s
    public void Update()
    {
        if (Time.time > lastUpdateTime + updateInterval)
        {
            UpdateTexture();
            lastUpdateTime = Time.time;
        }
    }

    void ResizeTexture()
    {
        nx = (int)dimSlider.value;

        texture = new RenderTexture(nx, nx, 0);
        texture.Create();
        displayMaterial.mainTexture = texture;
        buffer = new RenderTexture(texture.width, texture.height, texture.depth, texture.format);
        previousState = new RenderTexture(texture.width, texture.height, texture.depth, texture.format);
    }
}
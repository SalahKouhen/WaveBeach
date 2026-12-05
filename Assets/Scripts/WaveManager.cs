using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{

    public Slider dimSlider;

    public Material waveMaterial;
    public Texture2D waveTexture;
    public bool reflectiveBoundary;

    [Header("Wave matricies")]
    float[][] wave, wavep1, wavem1; // p1 is for plus 1 (in future 1 t step)

    [Header("Dimensions")]
    float Lx = 1;
    float Ly = 1;
    private float dx;
    private float dy; 
    private int nx, ny;

    float CFL = 0.5f;
    float c = 1;
    float dt;
    float t;
    [SerializeField] float floatToColorMultiplier = 2f;
    [SerializeField] float freq = 10f;      
    [SerializeField] float dampingFactor = 0.9f;
    private Vector2Int pulsePosition;

    // Start is called before the first frame update
    void Start()
    {
        dimSlider.onValueChanged.AddListener(delegate { UpdateTexture(); });

        nx = (int)dimSlider.value;
        ny = nx;
        dx = Lx / nx;
        dy = Ly / ny;
        waveTexture = new Texture2D(nx, ny, TextureFormat.RGBA32, false);

        // TO DO: Change this to jagged array and see if faster
        wave = new float[nx][];
        wavep1 = new float[nx][];
        wavem1 = new float[nx][];
        for (int i = 0; i < nx; i++){
            wave[i] = new float[ny];
            wavep1[i] = new float[ny];
            wavem1[i] = new float[ny];
        }
        waveMaterial.SetTexture("_MainTex", waveTexture);
        waveMaterial.SetTexture("_Displacement", waveTexture);
    }

    void WaveStep()
    {
        dt = CFL * dx / c;
        t += dt;

        if (reflectiveBoundary)
        {
            ApplyReflectiveBoundary();
        }
        else
        {
            ApplyAbsorbativeBoundary();
        }

        for (int i = 0; i < nx; i++)
        {
            for (int j = 0; j < ny; j++)
            {
                wavem1[i][j] = wave[i][j];
                wave[i][j] = wavep1[i][j];

            }
        }

        //Add the drip
        if ((pulsePosition.x < nx) & (pulsePosition.y < ny))
        {
            wave[pulsePosition.x][pulsePosition.y] = dt * dt * 20 * Mathf.Cos(t * Mathf.Rad2Deg * freq / 100f);
        }
            
        for (int i = 1; i < nx - 1; i++)
        {
            for (int j = 1; j < ny - 1; j++)
            {
                wavep1[i][j] = dampingFactor *(2f * wave[i][j] - wavem1[i][j] + CFL * CFL * (wave[i + 1][j] + wave[i - 1][j] + wave[i][j + 1] + wave[i][j - 1] - 4 * wave[i][j]));

            }
        }
    }

    void ApplyReflectiveBoundary()
    {
        // don't move the end points, then the wave will just reflect from it
        for (int i = 0; i < nx; i++)
        {
            wave[i][0] = 0f;
            wave[i][ny - 1] = 0f;
        }
        for (int j = 0; j < ny; j++)
        {
            wave[0][j] = 0f;
            wave[nx - 1][j] = 0f;
        }
    }

    void ApplyAbsorbativeBoundary()
    {
        // the value at the end point matches that on the interior which kills the wave
        for (int i = 0; i < nx; i++)
        {
            wavep1[i][0] = wave[i][1];
            wavep1[i][ny - 1] = wave[i][ny - 2];
        }
        for (int j = 0; j < ny; j++)
        {
            wavep1[0][j] = wave[1][j];
            wavep1[nx - 1][j] = wave[nx - 2][j];
        }
    }

    void ApplyMatrixToTexture(float[][] state, ref Texture2D tex, float floatToColorMultiplier)
    {
        for (int i = 0; i < nx; i++)
        {
            for (int j = 0; j < ny; j++)
            {
                float val = floatToColorMultiplier * wave[i][j]; 
                tex.SetPixel(i, j, new Color(-val + 0.5f, -val + 0.5f, -val + 0.5f, 1f));

            }
        }
        tex.Apply();
    }

    void FollowMouse()
    {
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit))
        {
            pulsePosition = new Vector2Int((int)(hit.textureCoord.x * nx), (int)(hit.textureCoord.y * ny));
        }
    }

    // Update is called once per frame
    void Update()
    {
        FollowMouse();
        WaveStep();
        ApplyMatrixToTexture(wave, ref waveTexture, floatToColorMultiplier);
        
    }

    void UpdateTexture()
    {
        nx = (int)dimSlider.value;
        ny = nx;
        dx = Lx / nx;
        dy = Ly / ny;
        waveTexture = new Texture2D(nx, ny, TextureFormat.RGBA32, false);

        wave = new float[nx][];
        wavep1 = new float[nx][];
        wavem1 = new float[nx][];
        for (int i = 0; i < nx; i++)
        {
            wave[i] = new float[ny];
            wavep1[i] = new float[ny];
            wavem1[i] = new float[ny];
        }
        waveMaterial.SetTexture("_MainTex", waveTexture);
        waveMaterial.SetTexture("_Displacement", waveTexture);
    }
}

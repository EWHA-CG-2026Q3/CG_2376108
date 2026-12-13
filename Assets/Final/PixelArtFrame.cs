using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class PixelArtFrame : MonoBehaviour
{
    [Header("픽셀 아트 캔버스 설정")]
    [SerializeField] private int width = 128;
    [SerializeField] private int height = 128;
    [SerializeField] private int tileSize = 32;

    [Header("단청 색상 팔레트")]
    [SerializeField] private Color redColor = new Color(0.65f, 0.12f, 0.12f);
    [SerializeField] private Color greenColor = new Color(0.08f, 0.42f, 0.28f);
    [SerializeField] private Color yellowColor = new Color(0.85f, 0.65f, 0.15f);
    [SerializeField] private Color blueColor = new Color(0.12f, 0.22f, 0.45f);
    [SerializeField] private Color bgColor = new Color(0.1f, 0.1f, 0.12f);

    void Start()
    {
        GenerateDancheongPattern();
    }

    [ContextMenu("단청 무늬 생성")]
    public void GenerateDancheongPattern()
    {
        Texture2D texture = new Texture2D(width, height);
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int localX = x % tileSize;
                int localY = y % tileSize;

                if (localX == 0 || localY == 0 || localX == tileSize - 1 || localY == tileSize - 1)
                {
                    texture.SetPixel(x, y, yellowColor);
                    continue;
                }

                if (localX == 1 || localY == 1 || localX == tileSize - 2 || localY == tileSize - 2)
                {
                    texture.SetPixel(x, y, redColor);
                    continue;
                }

                float cx = tileSize / 2f - 0.5f;
                float cy = tileSize / 2f - 0.5f;
                float dx = localX - cx;
                float dy = localY - cy;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float angle = Mathf.Atan2(dy, dx);

                float scale = tileSize / 16f;
                float wave = Mathf.Abs(Mathf.Cos(angle * 4f)) * 0.45f * scale;
                float d = dist / scale;

                Color pixelColor;

                if (d < 1.6f)
                {
                    pixelColor = yellowColor;
                }
                else if (d < 3.4f + (wave * 0.3f))
                {
                    pixelColor = redColor;
                }
                else if (d < 5.2f + (wave * 0.6f))
                {
                    pixelColor = greenColor;
                }
                else if (d < 6.8f + (wave * 0.8f))
                {
                    pixelColor = blueColor;
                }
                else
                {
                    bool isCornerAccent = (Mathf.Abs(dx) > tileSize * 0.36f && Mathf.Abs(dy) > tileSize * 0.36f);
                    pixelColor = isCornerAccent ? greenColor : bgColor;
                }

                texture.SetPixel(x, y, pixelColor);
            }
        }

        texture.Apply();

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.mainTexture = texture;

        mat.EnableKeyword("_EMISSION");
        mat.SetTexture("_EmissionMap", texture);
        mat.SetColor("_EmissionColor", Color.white * 0.3f);

        GetComponent<MeshRenderer>().sharedMaterial = mat;
    }
}
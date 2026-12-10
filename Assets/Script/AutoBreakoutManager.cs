
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AutoBreakoutManager : MonoBehaviour
{
    [Header("References")]
    public RectTransform brickContainer;
    public TMP_Text scoreText;
    public TMP_Text levelText;

    [Header("Brick Settings")]
    public int columns = 12;
    public int rows = 6;
    public Vector2 brickSize = new Vector2(115, 38);
    public float spacing = 8f;

    public List<RectTransform> Bricks = new List<RectTransform>();

    private int score = 0;
    private int level = 1;

    void Start()
    {
        GenerateBricks();
        UpdateUI();
    }

    public void GenerateBricks()
    {
        // 清除舊磚塊
        foreach (RectTransform brick in Bricks)
        {
            if (brick != null)
                Destroy(brick.gameObject);
        }

        Bricks.Clear();

        // 逐漸增加關卡難度
        int currentRows = Mathf.Min(rows + level - 1, 10);

        float totalWidth =
            columns * brickSize.x +
            (columns - 1) * spacing;

        float startX = -totalWidth / 2 + brickSize.x / 2;

        float startY = brickContainer.rect.height / 2
                       - brickSize.y / 2 - 20;

        for (int y = 0; y < currentRows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                GameObject obj = new GameObject(
                    "Brick",
                    typeof(RectTransform),
                    typeof(Image)
                );

                obj.transform.SetParent(brickContainer, false);

                RectTransform rect =
                    obj.GetComponent<RectTransform>();

                rect.sizeDelta = brickSize;

                rect.anchoredPosition = new Vector2(
                    startX + x * (brickSize.x + spacing),
                    startY - y * (brickSize.y + spacing)
                );

                Image image = obj.GetComponent<Image>();

                // 不同排使用不同顏色
                image.color = Color.HSVToRGB(
                    (float)y / currentRows,
                    0.8f,
                    1f
                );

                Bricks.Add(rect);
            }
        }
    }

    public void HitBrick(RectTransform brick)
    {
        if (!Bricks.Contains(brick))
            return;

        Bricks.Remove(brick);

        Destroy(brick.gameObject);

        score += 100;
        UpdateUI();

        // 全部清除，進入下一關
        if (Bricks.Count == 0)
        {
            level++;
            UpdateUI();
            GenerateBricks();
        }
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "SCORE: " + score;

        if (levelText != null)
            levelText.text = "LEVEL: " + level;
    }
}


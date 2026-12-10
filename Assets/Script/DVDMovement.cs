
using UnityEngine;
using TMPro;

public class DVDMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 300f;
    public float speedIncrease = 30f;
    public float maxSpeed = 1000f;

    [Header("Color")]
    public TMP_Text textComponent;

    private RectTransform rectTransform;
    private RectTransform canvasRect;

    private Vector2 direction;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasRect = transform.parent as RectTransform;

        // 取得 TMP 文字元件
        if (textComponent == null)
            textComponent = GetComponent<TMP_Text>();

        // 隨機初始方向
        direction = Random.insideUnitCircle.normalized;
    }

    void Update()
    {
        // 移動
        rectTransform.anchoredPosition +=
            direction * speed * Time.deltaTime;

        Vector2 canvasSize = canvasRect.rect.size;
        Vector2 textSize = rectTransform.rect.size;
        Vector2 pos = rectTransform.anchoredPosition;

        bool hitWall = false;

        // 左右碰撞
        if (pos.x + textSize.x / 2 >= canvasSize.x / 2)
        {
            direction.x = -Mathf.Abs(direction.x);
            hitWall = true;
        }
        else if (pos.x - textSize.x / 2 <= -canvasSize.x / 2)
        {
            direction.x = Mathf.Abs(direction.x);
            hitWall = true;
        }

        // 上下碰撞
        if (pos.y + textSize.y / 2 >= canvasSize.y / 2)
        {
            direction.y = -Mathf.Abs(direction.y);
            hitWall = true;
        }
        else if (pos.y - textSize.y / 2 <= -canvasSize.y / 2)
        {
            direction.y = Mathf.Abs(direction.y);
            hitWall = true;
        }

        // 撞牆後執行效果
        if (hitWall)
        {
            ChangeColor();
            IncreaseSpeed();
        }

        // 限制在 Canvas 範圍內
        pos.x = Mathf.Clamp(pos.x,
            -canvasSize.x / 2 + textSize.x / 2,
             canvasSize.x / 2 - textSize.x / 2);

        pos.y = Mathf.Clamp(pos.y,
            -canvasSize.y / 2 + textSize.y / 2,
             canvasSize.y / 2 - textSize.y / 2);

        rectTransform.anchoredPosition = pos;
    }

    // 隨機顏色
    void ChangeColor()
    {
        if (textComponent != null)
        {
            textComponent.color = Random.ColorHSV(
                0f, 1f,
                0.7f, 1f,
                0.8f, 1f
            );
        }
    }

    // 增加速度
    void IncreaseSpeed()
    {
        speed = Mathf.Min(speed + speedIncrease, maxSpeed);
    }
}

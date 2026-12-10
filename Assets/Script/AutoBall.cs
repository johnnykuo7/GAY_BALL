
using UnityEngine;
using TMPro;

public class AutoBall : MonoBehaviour
{
    [Header("References")]
    public RectTransform canvasRect;
    public AutoBreakoutManager gameManager;

    [Header("Movement")]
    public float speed = 450f;
    public float speedIncrease = 8f;
    public float maxSpeed = 1200f;

    private RectTransform ballRect;
    private TMP_Text ballText;
    private Vector2 direction;

    void Start()
    {
        ballRect = GetComponent<RectTransform>();
        ballText = GetComponent<TMP_Text>();

        // 初始移動方向
        direction = new Vector2(0.8f, 0.6f).normalized;
    }

    void Update()
    {
        Vector2 pos = ballRect.anchoredPosition;

        Vector2 halfSize = ballRect.rect.size / 2;

        // 記錄移動前的位置
        Vector2 previousPos = pos;

        // 移動
        pos += direction * speed * Time.deltaTime;

        float halfWidth = canvasRect.rect.width / 2;
        float halfHeight = canvasRect.rect.height / 2;

        bool hitWall = false;

        // 左右牆壁
        if (pos.x + halfSize.x >= halfWidth)
        {
            pos.x = halfWidth - halfSize.x;
            direction.x = -Mathf.Abs(direction.x);
            hitWall = true;
        }
        else if (pos.x - halfSize.x <= -halfWidth)
        {
            pos.x = -halfWidth + halfSize.x;
            direction.x = Mathf.Abs(direction.x);
            hitWall = true;
        }

        // 上下牆壁
        if (pos.y + halfSize.y >= halfHeight)
        {
            pos.y = halfHeight - halfSize.y;
            direction.y = -Mathf.Abs(direction.y);
            hitWall = true;
        }
        else if (pos.y - halfSize.y <= -halfHeight)
        {
            pos.y = -halfHeight + halfSize.y;
            direction.y = Mathf.Abs(direction.y);
            hitWall = true;
        }

        // 檢查磚塊碰撞
        CheckBrickCollision(pos, halfSize);

        // 牆壁碰撞效果
        if (hitWall)
            OnHit();

        ballRect.anchoredPosition = pos;
    }

    void CheckBrickCollision(Vector2 pos, Vector2 halfSize)
    {
        var bricks = gameManager.Bricks;

        for (int i = bricks.Count - 1; i >= 0; i--)
        {
            RectTransform brick = bricks[i];

            if (brick == null)
                continue;

            // 將磚塊位置轉換到 Canvas 座標
            Vector3 worldPos = brick.position;
            Vector2 brickPos =
                canvasRect.InverseTransformPoint(worldPos);

            Vector2 brickHalf =
                brick.rect.size / 2;

            float dx = Mathf.Abs(pos.x - brickPos.x);
            float dy = Mathf.Abs(pos.y - brickPos.y);

            bool overlapX =
                dx < halfSize.x + brickHalf.x;

            bool overlapY =
                dy < halfSize.y + brickHalf.y;

            if (overlapX && overlapY)
            {
                float penetrationX =
                    halfSize.x + brickHalf.x - dx;

                float penetrationY =
                    halfSize.y + brickHalf.y - dy;

                // 判斷從哪個方向撞擊
                if (penetrationX < penetrationY)
                {
                    direction.x *= -1;
                }
                else
                {
                    direction.y *= -1;
                }

                // 消除磚塊
                gameManager.HitBrick(brick);

                OnHit();

                break;
            }
        }
    }

    void OnHit()
    {
        // 隨機顏色
        if (ballText != null)
        {
            ballText.color = Random.ColorHSV(
                0f, 1f,
                0.7f, 1f,
                0.8f, 1f
            );
        }

        // 增加速度
        speed = Mathf.Min(
            speed + speedIncrease,
            maxSpeed
        );
    }
}

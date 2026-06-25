using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Animation")]
    public Sprite[] sprites;

    [Header("Movement")]
    public float strength = 5f;
    public float gravity = -9.81f;
    public float tilt = 5f;

    private SpriteRenderer spriteRenderer;
    private Vector3 direction;
    private int spriteIndex;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (sprites != null && sprites.Length > 0)
        {
            InvokeRepeating(nameof(AnimateSprite), 0.15f, 0.15f);
        }
    }

    private void OnEnable()
    {
        transform.position = new Vector3(
            transform.position.x,
            0f,
            transform.position.z
        );

        direction = Vector3.zero;
    }

    private void Update()
    {
        // Input keyboard dan mouse
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            direction = Vector3.up * strength;
        }

        // Input touchscreen
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                direction = Vector3.up * strength;
            }
        }

        // Gravity
        direction.y += gravity * Time.deltaTime;
        transform.position += direction * Time.deltaTime;

        // Rotasi burung
        transform.rotation = Quaternion.Euler(
            0f,
            0f,
            direction.y * tilt
        );
    }

    private void AnimateSprite()
    {
        if (sprites == null || sprites.Length == 0)
            return;

        spriteIndex++;

        if (spriteIndex >= sprites.Length)
        {
            spriteIndex = 0;
        }

        spriteRenderer.sprite = sprites[spriteIndex];
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            GameManager gameManager = FindFirstObjectByType<GameManager>();

            if (gameManager != null)
            {
                gameManager.GameOver();
            }
        }
        else if (other.CompareTag("Scoring"))
        {
            GameManager gameManager = FindFirstObjectByType<GameManager>();

            if (gameManager != null)
            {
                gameManager.IncreaseScore();
            }
        }
    }
}
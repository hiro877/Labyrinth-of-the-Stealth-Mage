using UnityEngine;

public abstract class PlayerActionZone : MonoBehaviour, IPlayerAction
{
    [SerializeField] private Vector3 iconOffset = new Vector3(0f, 0.75f, 0f);
    [SerializeField] private float iconScale = 0.35f;
    [SerializeField] private Color iconColor = new Color(1f, 0.86f, 0.25f, 1f);

    private GameObject actionIcon;

    protected virtual void Awake()
    {
        CreateDefaultIcon();
        HideActionIcon();
    }

    public virtual bool CanExecute(PlayerController playerController)
    {
        return playerController != null;
    }

    public abstract void Execute(PlayerController playerController);

    public void ShowActionIcon()
    {
        if (actionIcon != null)
        {
            actionIcon.SetActive(true);
        }
    }

    public void HideActionIcon()
    {
        if (actionIcon != null)
        {
            actionIcon.SetActive(false);
        }
    }

    private void CreateDefaultIcon()
    {
        actionIcon = new GameObject("ActionIcon");
        actionIcon.transform.SetParent(transform, false);
        actionIcon.transform.localPosition = iconOffset;
        actionIcon.transform.localScale = Vector3.one * iconScale;

        SpriteRenderer spriteRenderer = actionIcon.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = CreateIconSprite();
        spriteRenderer.color = iconColor;
        spriteRenderer.sortingOrder = 100;
    }

    private static Sprite CreateIconSprite()
    {
        const int size = 32;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;

        Color transparent = new Color(0f, 0f, 0f, 0f);
        Color white = Color.white;
        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float diamond = Mathf.Abs(x - center.x) + Mathf.Abs(y - center.y);
                texture.SetPixel(x, y, diamond <= 13f ? white : transparent);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}

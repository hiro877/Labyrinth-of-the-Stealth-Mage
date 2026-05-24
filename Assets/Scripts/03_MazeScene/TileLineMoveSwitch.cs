using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileLineMoveSwitch : MonoBehaviour
{
    private const float AdditionalPlayerDeathCheckYOffset = 0.8f;

    public enum LineType
    {
        Row,
        Column
    }

    public enum MoveDirection
    {
        Up,
        Down,
        Left,
        Right
    }

    [SerializeField] private Tilemap targetTilemap;
    [SerializeField] private TileBase warningTile;
    [SerializeField] private TileBase wallTile;
    [SerializeField] private TileBase supportedWallTile;
    [SerializeField] private TileBase wallWithLadderTile;
    [SerializeField] private LineType lineType = LineType.Row;
    [SerializeField] private MoveDirection moveDirection = MoveDirection.Right;
    [SerializeField] private int lineIndex;
    [SerializeField] private float warningDuration = 0.5f;
    [SerializeField] private float firstWarningDuration = 0.5f;
    [SerializeField] private int playerDeathSortingOrder = 1;
    [SerializeField] private bool triggerOnce = false;

    private bool isMoving = false;
    private bool hasTriggered = false;
    private static TileLineMoveSwitch activeSoundOwner;

    private struct TileMoveData
    {
        public Vector3Int source;
        public Vector3Int destination;
        public TileBase tile;
        public Color color;
        public Matrix4x4 transform;
        public TileFlags flags;
    }

    private struct LineExtents
    {
        public int min;
        public int max;
        public int tileCount;
    }

    private void Reset()
    {
        if (targetTilemap == null)
        {
            GameObject target = GameObject.Find("Collider1F");
            if (target != null)
            {
                targetTilemap = target.GetComponent<Tilemap>();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryActivate(other.GetComponent<PlayerController>());
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryActivate(collision.gameObject.GetComponent<PlayerController>());
    }

    private void TryActivate(PlayerController playerController)
    {
        if (playerController == null || isMoving || (triggerOnce && hasTriggered))
        {
            return;
        }

        activeSoundOwner = this;
        StartCoroutine(MoveLineCoroutine(playerController));
    }

    private IEnumerator MoveLineCoroutine(PlayerController playerController)
    {
        isMoving = true;
        hasTriggered = true;

        if (ShouldCompactAlongLine())
        {
            yield return MoveCompactedLineCoroutine(playerController);
            isMoving = false;
            yield break;
        }

        List<TileMoveData> movingTiles = CollectMovingTiles();
        yield return MoveTilesOneStepCoroutine(playerController, movingTiles, true);

        isMoving = false;
    }

    private IEnumerator MoveCompactedLineCoroutine(PlayerController playerController)
    {
        bool isFirstStep = true;

        while (true)
        {
            List<TileMoveData> movingTiles = CollectNextCompactionStepTiles();
            if (movingTiles.Count == 0)
            {
                yield break;
            }

            yield return MoveTilesOneStepCoroutine(playerController, movingTiles, isFirstStep);
            isFirstStep = false;

            if (playerController.playerState != PlayerController.PlayerState.Alive)
            {
                yield break;
            }
        }
    }

    private IEnumerator MoveTilesOneStepCoroutine(PlayerController playerController, List<TileMoveData> movingTiles, bool isFirstStep)
    {
        if (movingTiles.Count == 0)
        {
            yield break;
        }

        List<Vector3Int> warningPositions = PlaceWarningTiles(movingTiles);
        if (isFirstStep)
        {
            PlaySwitchSe(TileLineMoveSwitchSeType.Beep);
        }

        yield return new WaitForSeconds(isFirstStep ? firstWarningDuration : warningDuration);
        ClearWarningTiles(warningPositions);

        if (!MainGameScene.instance.isPlayerDieOrGoal && IsPlayerOnDestination(playerController, movingTiles))
        {
            MainGameScene.instance.isPlayerDieOrGoal = true;
            SetTargetTilemapSortingOrder(playerDeathSortingOrder);
            playerController.IgnoreInput();
            MainGameScene.instance.PlayerIsDead();
        }

        PlaySwitchSe(TileLineMoveSwitchSeType.Move);
        ApplyTileMoves(movingTiles);
        RefreshTilemapCollider();
    }

    private List<TileMoveData> CollectMovingTiles()
    {
        List<TileMoveData> movingTiles = new List<TileMoveData>();

        if (targetTilemap == null)
        {
            Debug.LogWarning($"{nameof(TileLineMoveSwitch)} requires a target tilemap.", this);
            return movingTiles;
        }

        BoundsInt bounds = targetTilemap.cellBounds;
        LineExtents extents;

        if (!TryGetLineExtents(bounds, out extents))
        {
            return movingTiles;
        }

        Vector3Int direction = GetMoveVector();
        foreach (Vector3Int position in bounds.allPositionsWithin)
        {
            if (!IsMovableLinePosition(position, extents) || !targetTilemap.HasTile(position))
            {
                continue;
            }

            movingTiles.Add(new TileMoveData
            {
                source = position,
                destination = position + direction,
                tile = targetTilemap.GetTile(position),
                color = targetTilemap.GetColor(position),
                transform = targetTilemap.GetTransformMatrix(position),
                flags = targetTilemap.GetTileFlags(position)
            });
        }

        return movingTiles;
    }

    private List<TileMoveData> CollectNextCompactionStepTiles()
    {
        List<TileMoveData> movingTiles = new List<TileMoveData>();
        List<Vector3Int> tilePositions = new List<Vector3Int>();

        if (targetTilemap == null)
        {
            Debug.LogWarning($"{nameof(TileLineMoveSwitch)} requires a target tilemap.", this);
            return movingTiles;
        }

        BoundsInt bounds = targetTilemap.cellBounds;
        Vector3Int direction = GetMoveVector();
        LineExtents extents;

        if (!TryGetLineExtents(bounds, out extents))
        {
            return movingTiles;
        }

        HashSet<Vector3Int> occupiedPositions = new HashSet<Vector3Int>();

        foreach (Vector3Int position in bounds.allPositionsWithin)
        {
            if (targetTilemap.HasTile(position))
            {
                occupiedPositions.Add(position);
            }
        }

        foreach (Vector3Int position in bounds.allPositionsWithin)
        {
            if (!IsMovableLinePosition(position, extents) || !targetTilemap.HasTile(position))
            {
                continue;
            }

            tilePositions.Add(position);
        }

        SortTilePositionsForCompaction(tilePositions);

        foreach (Vector3Int source in tilePositions)
        {
            Vector3Int destination = source + direction;

            if (!IsMovableLinePosition(destination, extents) || occupiedPositions.Contains(destination))
            {
                continue;
            }

            movingTiles.Add(new TileMoveData
            {
                source = source,
                destination = destination,
                tile = targetTilemap.GetTile(source),
                color = targetTilemap.GetColor(source),
                transform = targetTilemap.GetTransformMatrix(source),
                flags = targetTilemap.GetTileFlags(source)
            });

            occupiedPositions.Remove(source);
            occupiedPositions.Add(destination);
        }

        return movingTiles;
    }

    private bool ShouldCompactAlongLine()
    {
        return (lineType == LineType.Row && (moveDirection == MoveDirection.Left || moveDirection == MoveDirection.Right))
            || (lineType == LineType.Column && (moveDirection == MoveDirection.Up || moveDirection == MoveDirection.Down));
    }

    private void SortTilePositionsForCompaction(List<Vector3Int> tilePositions)
    {
        tilePositions.Sort((a, b) =>
        {
            switch (moveDirection)
            {
                case MoveDirection.Up:
                    return b.y.CompareTo(a.y);
                case MoveDirection.Down:
                    return a.y.CompareTo(b.y);
                case MoveDirection.Left:
                    return a.x.CompareTo(b.x);
                case MoveDirection.Right:
                default:
                    return b.x.CompareTo(a.x);
            }
        });
    }

    private bool TryGetLineExtents(BoundsInt bounds, out LineExtents extents)
    {
        extents = new LineExtents
        {
            min = int.MaxValue,
            max = int.MinValue,
            tileCount = 0
        };

        if (lineType == LineType.Row)
        {
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                Vector3Int position = new Vector3Int(x, lineIndex, 0);
                if (!targetTilemap.HasTile(position))
                {
                    continue;
                }

                extents.min = Mathf.Min(extents.min, x);
                extents.max = Mathf.Max(extents.max, x);
                extents.tileCount++;
            }
        }
        else
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int position = new Vector3Int(lineIndex, y, 0);
                if (!targetTilemap.HasTile(position))
                {
                    continue;
                }

                extents.min = Mathf.Min(extents.min, y);
                extents.max = Mathf.Max(extents.max, y);
                extents.tileCount++;
            }
        }

        return extents.tileCount >= 3;
    }

    private bool IsMovableLinePosition(Vector3Int position, LineExtents extents)
    {
        if (lineType == LineType.Row)
        {
            return position.y == lineIndex && position.x > extents.min && position.x < extents.max;
        }

        return position.x == lineIndex && position.y > extents.min && position.y < extents.max;
    }

    private Vector3Int GetMoveVector()
    {
        switch (moveDirection)
        {
            case MoveDirection.Up:
                return Vector3Int.up;
            case MoveDirection.Down:
                return Vector3Int.down;
            case MoveDirection.Left:
                return Vector3Int.left;
            case MoveDirection.Right:
            default:
                return Vector3Int.right;
        }
    }

    private List<Vector3Int> PlaceWarningTiles(List<TileMoveData> movingTiles)
    {
        List<Vector3Int> warningPositions = new List<Vector3Int>();

        if (warningTile == null)
        {
            return warningPositions;
        }

        foreach (TileMoveData movingTile in movingTiles)
        {
            if (targetTilemap.HasTile(movingTile.destination))
            {
                continue;
            }

            targetTilemap.SetTile(movingTile.destination, warningTile);
            warningPositions.Add(movingTile.destination);
        }

        return warningPositions;
    }

    private void ClearWarningTiles(List<Vector3Int> warningPositions)
    {
        foreach (Vector3Int position in warningPositions)
        {
            targetTilemap.SetTile(position, null);
        }
    }

    private bool IsPlayerOnDestination(PlayerController playerController, List<TileMoveData> movingTiles)
    {
        Vector3 playerPosition = MainGameScene.instance != null
            ? MainGameScene.instance.GetPlayerColCenter()
            : playerController.transform.position;
        Vector3Int playerCell = targetTilemap.WorldToCell(playerPosition);

        foreach (TileMoveData movingTile in movingTiles)
        {
            if (movingTile.destination == playerCell)
            {
                return true;
            }

            if (IsPlayerInAdditionalDeathArea(playerPosition, movingTile.destination))
            {
                return true;
            }
        }

        return false;
    }

    private bool IsPlayerInAdditionalDeathArea(Vector3 playerPosition, Vector3Int destination)
    {
        Vector3 destinationCenter = targetTilemap.GetCellCenterWorld(destination);
        Vector3 rightCellCenter = targetTilemap.GetCellCenterWorld(destination + Vector3Int.right);
        float halfCellWidth = Mathf.Abs(rightCellCenter.x - destinationCenter.x) * 0.5f;

        return Mathf.Abs(playerPosition.x - destinationCenter.x) <= halfCellWidth
            && playerPosition.y >= destinationCenter.y
            && playerPosition.y <= destinationCenter.y + AdditionalPlayerDeathCheckYOffset;
    }

    private void ApplyTileMoves(List<TileMoveData> movingTiles)
    {
        HashSet<Vector3Int> destinationPositions = new HashSet<Vector3Int>();
        HashSet<Vector3Int> wallAppearanceUpdatePositions = new HashSet<Vector3Int>();

        foreach (TileMoveData movingTile in movingTiles)
        {
            destinationPositions.Add(movingTile.destination);
            wallAppearanceUpdatePositions.Add(movingTile.source + Vector3Int.up);
            wallAppearanceUpdatePositions.Add(movingTile.destination + Vector3Int.up);
        }

        foreach (TileMoveData movingTile in movingTiles)
        {
            targetTilemap.SetTile(movingTile.source, null);
        }

        HashSet<Vector3Int> occupiedAfterMove = CollectOccupiedPositions();
        foreach (Vector3Int destination in destinationPositions)
        {
            occupiedAfterMove.Add(destination);
        }

        foreach (TileMoveData movingTile in movingTiles)
        {
            targetTilemap.SetTile(movingTile.destination, SelectDestinationTile(movingTile.destination, occupiedAfterMove, movingTile.tile));
            targetTilemap.SetTileFlags(movingTile.destination, TileFlags.None);
            targetTilemap.SetTransformMatrix(movingTile.destination, movingTile.transform);
            targetTilemap.SetColor(movingTile.destination, movingTile.color);
            targetTilemap.SetTileFlags(movingTile.destination, movingTile.flags);
        }

        UpdateWallAppearance(wallAppearanceUpdatePositions, destinationPositions, occupiedAfterMove);
    }

    private void UpdateWallAppearance(HashSet<Vector3Int> updatePositions, HashSet<Vector3Int> destinationPositions, HashSet<Vector3Int> occupiedAfterMove)
    {
        foreach (Vector3Int position in updatePositions)
        {
            if (!occupiedAfterMove.Contains(position) || destinationPositions.Contains(position))
            {
                continue;
            }

            ChangeTileKeepingVisualState(position, SelectTileByBelow(position, occupiedAfterMove));
        }
    }

    private HashSet<Vector3Int> CollectOccupiedPositions()
    {
        HashSet<Vector3Int> occupiedPositions = new HashSet<Vector3Int>();
        BoundsInt bounds = targetTilemap.cellBounds;

        foreach (Vector3Int position in bounds.allPositionsWithin)
        {
            if (targetTilemap.HasTile(position))
            {
                occupiedPositions.Add(position);
            }
        }

        return occupiedPositions;
    }

    private TileBase SelectDestinationTile(Vector3Int destination, HashSet<Vector3Int> occupiedAfterMove, TileBase fallbackTile)
    {
        TileBase tile = SelectTileByBelow(destination, occupiedAfterMove);
        return tile != null ? tile : fallbackTile;
    }

    private TileBase SelectTileByBelow(Vector3Int position, HashSet<Vector3Int> occupiedAfterMove)
    {
        if (occupiedAfterMove.Contains(position + Vector3Int.down))
        {
            return supportedWallTile;
        }

        return wallTile;
    }

    private void ChangeTileKeepingVisualState(Vector3Int position, TileBase tile)
    {
        if (tile == null || !targetTilemap.HasTile(position) || targetTilemap.GetTile(position) == wallWithLadderTile)
        {
            return;
        }

        Color color = targetTilemap.GetColor(position);
        Matrix4x4 transform = targetTilemap.GetTransformMatrix(position);
        TileFlags flags = targetTilemap.GetTileFlags(position);

        targetTilemap.SetTile(position, tile);
        targetTilemap.SetTileFlags(position, TileFlags.None);
        targetTilemap.SetTransformMatrix(position, transform);
        targetTilemap.SetColor(position, color);
        targetTilemap.SetTileFlags(position, flags);
    }

    private void PlaySwitchSe(TileLineMoveSwitchSeType seType)
    {
        if (activeSoundOwner != this || SwitchManager.instance == null)
        {
            return;
        }

        SwitchManager.instance.PlayTileLineMoveSwitchSe(seType);
    }

    private void SetTargetTilemapSortingOrder(int sortingOrder)
    {
        if (targetTilemap == null)
        {
            return;
        }

        TilemapRenderer tilemapRenderer = targetTilemap.GetComponent<TilemapRenderer>();
        if (tilemapRenderer != null)
        {
            tilemapRenderer.sortingOrder = sortingOrder;
        }
    }

    private void RefreshTilemapCollider()
    {
        targetTilemap.RefreshAllTiles();

        TilemapCollider2D tilemapCollider = targetTilemap.GetComponent<TilemapCollider2D>();
        if (tilemapCollider != null)
        {
            tilemapCollider.ProcessTilemapChanges();
        }
    }
}

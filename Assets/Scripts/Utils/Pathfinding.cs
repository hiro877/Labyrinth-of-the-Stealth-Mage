using System.Collections.Generic;
using UnityEngine;
using Unity.Mathematics;
using Unity.Collections;
using Unity.Jobs;
using Unity.Burst;
using UnityEngine.Tilemaps;

public class Pathfinding {

    private const int MOVE_STRAIGHT_COST = 10;
    private const int MOVE_DIAGONAL_COST = 14;
    // private const int MOVE_DIAGONAL_COST = int.MaxValue;

    private NativeArray<Vector2> pathVectorList;
    private int2 gridSize = new int2(100, 100);
    private NativeArray<FindPathJob.PathNode> pathNodeArray;
    private int2 gridOffset;
    // private Tilemap tilemap;
    // private Tilemap canNotWalkTilemap;

    public Pathfinding (int2 gridSize, int2 gridOffset){
        this.gridSize = gridSize;
        this.gridOffset = gridOffset;

        pathNodeArray = new NativeArray<FindPathJob.PathNode>(gridSize.x * gridSize.y, Allocator.Persistent);
        // tilemap = GameObject.FindWithTag("Walls").GetComponent<Tilemap>();
        // canNotWalkTilemap = GameObject.FindWithTag("EnemyCanNotWalk").GetComponent<Tilemap>();
        InitSetPathNode();
    }
    ~Pathfinding(){
        if (!pathNodeArray.IsCreated){
            pathNodeArray.Dispose();
        }
    }

    public void Destroy(){
        // Debug.Log(pathNodeArray.IsCreated);
        pathNodeArray.Dispose();
        // Debug.Log(pathNodeArray.IsCreated);
    }

    private void InitSetPathNode(){
        for (int x = 0; x < gridSize.x; x++) {
            for (int y = 0; y < gridSize.y; y++) {
                FindPathJob.PathNode pathNode = new FindPathJob.PathNode();
                pathNode.x = x;
                pathNode.y = y;
                pathNode.index = CalculateIndex(x, y, gridSize.x);

                pathNode.isWalkable = true;
                pathNode.cameFromNodeIndex = -1;
                pathNode.gCostWeight = 0;   //Add Hiro877
                pathNodeArray[pathNode.index] = pathNode;
            }
        }
        // pathNodeArray = SetWallsPlace(pathNodeArray);
    }

    public List<Vector2> FindPath(int2 startPosition, int2 endPosition) {
        float startTime = Time.realtimeSinceStartup;

        pathVectorList = new NativeArray<Vector2>(100, Allocator.TempJob);

        int pathNodeIndex;
        for (int x = 0; x < gridSize.x; x++) {
            for (int y = 0; y < gridSize.y; y++) {
                pathNodeIndex = CalculateIndex(x, y, gridSize.x);
                FindPathJob.PathNode pathNode = pathNodeArray[pathNodeIndex];

                // pathNode.gCost = int.MaxValue;  //Original
                pathNode.gCost = 1000000;
                pathNode.hCost = CalculateDistanceCost(new int2(x, y), endPosition);
                pathNode.CalculateFCost();

                pathNode.cameFromNodeIndex = -1;

                pathNodeArray[pathNodeIndex] = pathNode;
            }
        }

        FindPathJob findPathJob = new FindPathJob { 
            startPosition = startPosition, 
            endPosition = endPosition,
            pathVectorList = pathVectorList,
            gridSize = gridSize,
            gridOffset = gridOffset,
            pathNodeArray = pathNodeArray,
            
        };
        JobHandle jobhandle = findPathJob.Schedule();
        jobhandle.Complete();
        List<Vector2> targetVectorList = MakeTargetPosition(findPathJob.pathVectorList);
        // Debug.Log("findPathJob.findPathMaxIndex "+findPathJob.findPathMaxIndex);
        // Debug.Log("findPathMaxIndex "+findPathMaxIndex);
        // findPathMaxIndex = findPathJob.findPathMaxIndex;
        // Debug.Log("findPathJob.findPathMaxIndex "+findPathJob.findPathMaxIndex);
        
        pathVectorList.Dispose();

        // Debug.Log("Time: " + ((Time.realtimeSinceStartup - startTime) * 1000f));
        return targetVectorList;
    }

    private List<Vector2> MakeTargetPosition(NativeArray<Vector2> pathVectorList){
        List<Vector2>  targetVectorList = new List<Vector2>();
        foreach (Vector3 vector in pathVectorList)
        {   
            targetVectorList.Add(vector);
        }

        return targetVectorList;
    }

    private int CalculateIndex(int x, int y, int gridWidth) {
        return x + y * gridWidth; // original
        // return x+gridOffset.x + (y + gridOffset.y)*gridWidth;
    }

    private int CalculateDistanceCost(int2 aPosition, int2 bPosition) {
        int xDistance = math.abs(aPosition.x - bPosition.x);
        int yDistance = math.abs(aPosition.y - bPosition.y);
        int remaining = math.abs(xDistance - yDistance);
        return MOVE_DIAGONAL_COST * math.min(xDistance, yDistance) + MOVE_STRAIGHT_COST * remaining;
    }

    // private NativeArray<FindPathJob.PathNode> SetWallsPlace(NativeArray<FindPathJob.PathNode> pathNodeArray){

    //     FindPathJob.PathNode walkablePathNode;
    //     int2 wallPosition;
    //     foreach (var position in tilemap.cellBounds.allPositionsWithin) {
    //         if (!tilemap.HasTile(position)) {
    //             continue;
    //         }
 
    //         // Tile is not empty; do stuff
    //         wallPosition =GetXY(position);
    //         walkablePathNode = pathNodeArray[CalculateIndex(wallPosition[0], wallPosition[1], gridSize.x)];
    //         walkablePathNode.SetIsWalkable(false);
    //         pathNodeArray[CalculateIndex(wallPosition[0], wallPosition[1], gridSize.x)] = walkablePathNode;
    //     }

    //     // foreach (var position in canNotWalkTilemap.cellBounds.allPositionsWithin) {
    //     //     if (!canNotWalkTilemap.HasTile(position)) {
    //     //         continue;
    //     //     }
 
    //     //     // Tile is not empty; do stuff
    //     //     wallPosition =GetXY(position);
    //     //     walkablePathNode = pathNodeArray[CalculateIndex(wallPosition[0], wallPosition[1], gridSize.x)];
    //     //     walkablePathNode.SetIsWalkable(false);
    //     //     pathNodeArray[CalculateIndex(wallPosition[0], wallPosition[1], gridSize.x)] = walkablePathNode;
    //     // }

    //     // Place Testing Walls
    //     // FindPathJob.PathNode walkablePathNode = pathNodeArray[CalculateIndex(12, 11, gridSize.x)];
    //     // walkablePathNode.SetIsWalkable(false);
    //     // pathNodeArray[CalculateIndex(12, 11, gridSize.x)] = walkablePathNode;

    //     // walkablePathNode = pathNodeArray[CalculateIndex(13, 11, gridSize.x)];
    //     // walkablePathNode.SetIsWalkable(false);
    //     // pathNodeArray[CalculateIndex(13, 11, gridSize.x)] = walkablePathNode;

    //     // walkablePathNode = pathNodeArray[CalculateIndex(14, 11, gridSize.x)];
    //     // walkablePathNode.SetIsWalkable(false);
    //     // pathNodeArray[CalculateIndex(14, 11, gridSize.x)] = walkablePathNode;

    //     return pathNodeArray;
    // }

    public void SetWallsPlace(Tilemap tilemap){

        FindPathJob.PathNode walkablePathNode;
        int2 wallPosition;
        foreach (var position in tilemap.cellBounds.allPositionsWithin) {
            if (!tilemap.HasTile(position)) {
                continue;
            }
 
            // Tile is not empty; do stuff
            wallPosition =GetXY(position);
            walkablePathNode = pathNodeArray[CalculateIndex(wallPosition[0], wallPosition[1], gridSize.x)];
            walkablePathNode.SetIsWalkable(false);
            pathNodeArray[CalculateIndex(wallPosition[0], wallPosition[1], gridSize.x)] = walkablePathNode;
        }
    }

    public void SetGCost(Tilemap tilemap, int cost){

        FindPathJob.PathNode pathNode;
        int2 setPosition;
        foreach (var position in tilemap.cellBounds.allPositionsWithin) {
            if (!tilemap.HasTile(position)) {
                continue;
            }
            // Debug.Log("333333333333333: "+position);
 
            // Tile is not empty; do stuff
            setPosition =GetXY(position);
            pathNode = pathNodeArray[CalculateIndex(setPosition[0], setPosition[1], gridSize.x)];
            pathNode.gCostWeight = cost;
            pathNodeArray[CalculateIndex(setPosition[0], setPosition[1], gridSize.x)] = pathNode;
            // Debug.Log(pathNode.gCost);
        }
    }

    public void SetGCost(List<Vector3> coordinates, int cost){
        // coordinates: Tileの左下の座標を指定
        FindPathJob.PathNode pathNode;
        int2 setPosition;
        foreach (Vector3 coordinate in coordinates)
        {
            setPosition =GetXY(coordinate);
            pathNode = pathNodeArray[CalculateIndex(setPosition[0], setPosition[1], gridSize.x)];
            pathNode.gCostWeight = cost;
            pathNodeArray[CalculateIndex(setPosition[0], setPosition[1], gridSize.x)] = pathNode;
        }

        // FindPathJob.PathNode pathNode;
        // int2 setPosition;
        // foreach (var position in tilemap.cellBounds.allPositionsWithin) {
        //     if (!tilemap.HasTile(position)) {
        //         continue;
        //     }
        //     Debug.Log("333333333333333");
 
        //     // Tile is not empty; do stuff
        //     setPosition =GetXY(position);
        //     Debug.Log(position);
        //     pathNode = pathNodeArray[CalculateIndex(setPosition[0], setPosition[1], gridSize.x)];
        //     pathNode.gCostWeight = cost;
        //     pathNodeArray[CalculateIndex(setPosition[0], setPosition[1], gridSize.x)] = pathNode;
        //     // Debug.Log(pathNode.gCost);
        // }
    }

    // public void ChangePathNode(Tilemap tilemap){
    //     FindPathJob.PathNode walkablePathNode;
    //     int2 wallPosition;
    //     foreach (var position in tilemap.cellBounds.allPositionsWithin) {
    //         wallPosition =GetXY(position);
    //         int calcIndex = CalculateIndex(wallPosition[0], wallPosition[1], gridSize.x);
    //         walkablePathNode = pathNodeArray[calcIndex];
    //         if (!tilemap.HasTile(position)) {
    //             walkablePathNode.SetIsWalkable(true);
    //         }else{
    //             walkablePathNode.SetIsWalkable(false);
    //         }
   
    //         pathNodeArray[calcIndex] = walkablePathNode;
    //     }
    // }

    [BurstCompile]
    private struct FindPathJob : IJob {

        public int2 startPosition;
        public int2 endPosition;
        public NativeArray<Vector2> pathVectorList;
        public int2 gridSize;
        public int2 gridOffset;

        public NativeArray<PathNode> pathNodeArray;

        public void Execute() {


            // for (int x = 0; x < gridSize.x; x++) {
            //     for (int y = 0; y < gridSize.y; y++) {
            //         PathNode pathNode = new PathNode();
            //         pathNode.x = x;
            //         pathNode.y = y;
            //         pathNode.index = CalculateIndex(x, y, gridSize.x);

            //         pathNode.gCost = int.MaxValue;
            //         pathNode.hCost = CalculateDistanceCost(new int2(x, y), endPosition);
            //         pathNode.CalculateFCost();

            //         pathNode.isWalkable = true;
            //         pathNode.cameFromNodeIndex = -1;

            //         pathNodeArray[pathNode.index] = pathNode;
            //     }
            // }

            
            // Place Testing Walls
            // {
            //     PathNode walkablePathNode = pathNodeArray[CalculateIndex(12, 11, gridSize.x)];
            //     walkablePathNode.SetIsWalkable(false);
            //     pathNodeArray[CalculateIndex(12, 11, gridSize.x)] = walkablePathNode;

            //     walkablePathNode = pathNodeArray[CalculateIndex(13, 11, gridSize.x)];
            //     walkablePathNode.SetIsWalkable(false);
            //     pathNodeArray[CalculateIndex(13, 11, gridSize.x)] = walkablePathNode;

            //     walkablePathNode = pathNodeArray[CalculateIndex(14, 11, gridSize.x)];
            //     walkablePathNode.SetIsWalkable(false);
            //     pathNodeArray[CalculateIndex(14, 11, gridSize.x)] = walkablePathNode;
            // }
            

            // NativeArray<int2> neighbourOffsetArray = new NativeArray<int2>(8, Allocator.Temp);
            // neighbourOffsetArray[0] = new int2(-1, 0); // Left
            // neighbourOffsetArray[1] = new int2(+1, 0); // Right
            // neighbourOffsetArray[2] = new int2(0, +1); // Up
            // neighbourOffsetArray[3] = new int2(0, -1); // Down
            // neighbourOffsetArray[4] = new int2(-1, -1); // Left Down
            // neighbourOffsetArray[5] = new int2(-1, +1); // Left Up
            // neighbourOffsetArray[6] = new int2(+1, -1); // Right Down
            // neighbourOffsetArray[7] = new int2(+1, +1); // Right Up

            NativeArray<int2> neighbourOffsetArray = new NativeArray<int2>(4, Allocator.Temp);
            neighbourOffsetArray[0] = new int2(-1, 0); // Left
            neighbourOffsetArray[1] = new int2(+1, 0); // Right
            neighbourOffsetArray[2] = new int2(0, +1); // Up
            neighbourOffsetArray[3] = new int2(0, -1); // Down
            
            int endNodeIndex = CalculateIndex(endPosition.x, endPosition.y, gridSize.x);

            PathNode startNode = pathNodeArray[CalculateIndex(startPosition.x, startPosition.y, gridSize.x)];
            startNode.gCost = 0;
            startNode.CalculateFCost();
            pathNodeArray[startNode.index] = startNode;

            NativeList<int> openList = new NativeList<int>(Allocator.Temp);
            NativeList<int> closedList = new NativeList<int>(Allocator.Temp);

            openList.Add(startNode.index);

            while (openList.Length > 0) {
                int currentNodeIndex = GetLowestCostFNodeIndex(openList, pathNodeArray);
                PathNode currentNode = pathNodeArray[currentNodeIndex];

                if (currentNodeIndex == endNodeIndex) {
                    // Reached our destination!
                    break;
                }

                // Remove current node from Open List
                for (int i = 0; i < openList.Length; i++) {
                    if (openList[i] == currentNodeIndex) {
                        openList.RemoveAtSwapBack(i);
                        break;
                    }
                }

                closedList.Add(currentNodeIndex);

                for (int i = 0; i < neighbourOffsetArray.Length; i++) {
                    int2 neighbourOffset = neighbourOffsetArray[i];
                    int2 neighbourPosition = new int2(currentNode.x + neighbourOffset.x, currentNode.y + neighbourOffset.y);

                    if (!IsPositionInsideGrid(neighbourPosition, gridSize)) {
                        // Neighbour not valid position
                        continue;
                    }

                    int neighbourNodeIndex = CalculateIndex(neighbourPosition.x, neighbourPosition.y, gridSize.x);

                    if (closedList.Contains(neighbourNodeIndex)) {
                        // Already searched this node
                        continue;
                    }

                    PathNode neighbourNode = pathNodeArray[neighbourNodeIndex];
                    if (!neighbourNode.isWalkable) {
                        // Not walkable
                        continue;
                    }

                    int2 currentNodePosition = new int2(currentNode.x, currentNode.y);

	                int tentativeGCost = currentNode.gCost + CalculateDistanceCost(currentNodePosition, neighbourPosition);
                    // Debug.Log(currentNode.gCost+", "+neighbourNode.gCost);
	                if (tentativeGCost < neighbourNode.gCost) {
		                neighbourNode.cameFromNodeIndex = currentNodeIndex;
		                neighbourNode.gCost = tentativeGCost;
		                neighbourNode.CalculateFCost();
		                pathNodeArray[neighbourNodeIndex] = neighbourNode;

		                if (!openList.Contains(neighbourNode.index)) {
			                openList.Add(neighbourNode.index);
		                }
	                }

                }
            }

            PathNode endNode = pathNodeArray[endNodeIndex];
            if (endNode.cameFromNodeIndex == -1) {
                // Didn't find a path!
                Debug.Log("<color=red>"+"Didn't find a path!"+"</color>");
                pathVectorList[0] = new Vector2(0.01f, 0.01f);
            } else {
                // Found a path
                NativeList<int2> path = CalculatePath(pathNodeArray, endNode);

                int index = 0;
                for (int i = path.Length -1; i >= 0; i--){
                    pathVectorList[index] = (new Vector2 (path[i][0]+gridOffset.x+0.5f, path[i][1]+gridOffset.y+0.5f));
                    index++;
                }
                // Debug.Log("index " + index);
                pathVectorList[0] = new Vector2(index-1, index-1);
                path.Dispose();
            }

            // pathNodeArray.Dispose();
            neighbourOffsetArray.Dispose();
            openList.Dispose();
            closedList.Dispose();
        }
        
        private NativeList<int2> CalculatePath(NativeArray<PathNode> pathNodeArray, PathNode endNode) {
            if (endNode.cameFromNodeIndex == -1) {
                // Couldn't find a path!
                return new NativeList<int2>(Allocator.Temp);
            } else {
                // Found a path
                NativeList<int2> path = new NativeList<int2>(Allocator.Temp);
                path.Add(new int2(endNode.x, endNode.y));

                PathNode currentNode = endNode;
                while (currentNode.cameFromNodeIndex != -1) {
                    PathNode cameFromNode = pathNodeArray[currentNode.cameFromNodeIndex];
                    path.Add(new int2(cameFromNode.x, cameFromNode.y));
                    currentNode = cameFromNode;
                }

                return path;
            }
        }

        private bool IsPositionInsideGrid(int2 gridPosition, int2 gridSize) {
            return
                gridPosition.x >= 0 && 
                gridPosition.y >= 0 &&
                gridPosition.x < gridSize.x &&
                gridPosition.y < gridSize.y;
        }

        private int CalculateIndex(int x, int y, int gridWidth) {
            return x + y * gridWidth;
        }

        private int CalculateDistanceCost(int2 aPosition, int2 bPosition) {
            int xDistance = math.abs(aPosition.x - bPosition.x);
            int yDistance = math.abs(aPosition.y - bPosition.y);
            int remaining = math.abs(xDistance - yDistance);
            return MOVE_DIAGONAL_COST * math.min(xDistance, yDistance) + MOVE_STRAIGHT_COST * remaining;
        }

    
        private int GetLowestCostFNodeIndex(NativeList<int> openList, NativeArray<PathNode> pathNodeArray) {
            PathNode lowestCostPathNode = pathNodeArray[openList[0]];
            for (int i = 1; i < openList.Length; i++) {
                PathNode testPathNode = pathNodeArray[openList[i]];
                if (testPathNode.fCost < lowestCostPathNode.fCost) {
                    lowestCostPathNode = testPathNode;
                }
            }
            return lowestCostPathNode.index;
        }

        public struct PathNode {
            public int x;
            public int y;

            public int index;

            public int gCost;
            public int hCost;
            public int fCost;

            public bool isWalkable;

            public int cameFromNodeIndex;
            public int gCostWeight; //Add Hiro877

            public void CalculateFCost() {
                // fCost = gCost + hCost;  //Original
                fCost = gCost + hCost + gCostWeight;
            }

            public void SetIsWalkable(bool isWalkable) {
                this.isWalkable = isWalkable;
            }
        }

    }

    // public void GetXY(Vector3 worldPosition, out int x, out int y) {
    //     float cellSize = 1f;
    //     Vector3 originPosition = new Vector3(-15f, -10f);
    //     x = Mathf.FloorToInt((worldPosition - originPosition).x / cellSize);
    //     y = Mathf.FloorToInt((worldPosition - originPosition).y / cellSize);
    // }

    public int2 GetXY(Vector3 worldPosition) {
        float cellSize = 1f;
        // Vector3 originPosition = new Vector3(-15f, -10f);
        Vector3 originPosition = new Vector3(gridOffset.x, gridOffset.y);
        int x = Mathf.FloorToInt((worldPosition - originPosition).x / cellSize);
        int y = Mathf.FloorToInt((worldPosition - originPosition).y / cellSize);
        return new int2(x, y);
    }

}

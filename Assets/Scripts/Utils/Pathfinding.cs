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
    private int currentSearchId;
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
                pathNode.searchId = 0;
                pathNode.heapIndex = -1;
                pathNodeArray[pathNode.index] = pathNode;
            }
        }
        // pathNodeArray = SetWallsPlace(pathNodeArray);
    }

    private void ResetSearchIds(){
        for (int i = 0; i < pathNodeArray.Length; i++) {
            FindPathJob.PathNode pathNode = pathNodeArray[i];
            pathNode.searchId = 0;
            pathNode.heapIndex = -1;
            pathNodeArray[i] = pathNode;
        }
    }

    public List<Vector2> FindPath(int2 startPosition, int2 endPosition) {
        pathVectorList = new NativeArray<Vector2>(100, Allocator.TempJob);
        if(!IsPositionInsideGrid(startPosition) || !IsPositionInsideGrid(endPosition)){
            List<Vector2> didntFindPathList = new List<Vector2>();
            didntFindPathList.Add(new Vector2(0.01f, 0.01f));
            pathVectorList.Dispose();
            return didntFindPathList;
        }

        currentSearchId++;
        if(currentSearchId == int.MaxValue){
            currentSearchId = 1;
            ResetSearchIds();
        }

        FindPathJob findPathJob = new FindPathJob { 
            startPosition = startPosition, 
            endPosition = endPosition,
            pathVectorList = pathVectorList,
            gridSize = gridSize,
            gridOffset = gridOffset,
            pathNodeArray = pathNodeArray,
            searchId = currentSearchId,
        };
        JobHandle jobhandle = findPathJob.Schedule();
        jobhandle.Complete();
        List<Vector2> targetVectorList = MakeTargetPosition(findPathJob.pathVectorList);
        // Debug.Log("findPathJob.findPathMaxIndex "+findPathJob.findPathMaxIndex);
        // Debug.Log("findPathMaxIndex "+findPathMaxIndex);
        // findPathMaxIndex = findPathJob.findPathMaxIndex;
        // Debug.Log("findPathJob.findPathMaxIndex "+findPathJob.findPathMaxIndex);
        
        pathVectorList.Dispose();

        return targetVectorList;
    }

    public void WarmUp(){
        FindPath(new int2(1, 1), new int2(2, 1));
    }

    private List<Vector2> MakeTargetPosition(NativeArray<Vector2> pathVectorList){
        Vector2 pathInfo = pathVectorList[0];
        if (pathInfo == new Vector2(0.01f, 0.01f)) {
            List<Vector2> didntFindPathList = new List<Vector2>(1);
            didntFindPathList.Add(pathInfo);
            return didntFindPathList;
        }

        int pathLength = Mathf.Max(0, (int)pathInfo.x);
        int copyCount = Mathf.Min(pathLength, pathVectorList.Length - 1);
        List<Vector2> targetVectorList = new List<Vector2>(copyCount + 1);
        targetVectorList.Add(pathInfo);
        for (int i = 1; i <= copyCount; i++) {
            targetVectorList.Add(pathVectorList[i]);
        }

        return targetVectorList;
    }

    private int CalculateIndex(int x, int y, int gridWidth) {
        return x + y * gridWidth; // original
        // return x+gridOffset.x + (y + gridOffset.y)*gridWidth;
    }

    private bool IsPositionInsideGrid(int2 gridPosition) {
        return
            gridPosition.x >= 0 &&
            gridPosition.y >= 0 &&
            gridPosition.x < gridSize.x &&
            gridPosition.y < gridSize.y;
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
        if(tilemap == null){
            return;
        }

        FindPathJob.PathNode walkablePathNode;
        int2 wallPosition;
        foreach (var position in tilemap.cellBounds.allPositionsWithin) {
            if (!tilemap.HasTile(position)) {
                continue;
            }
 
            // Tile is not empty; do stuff
            wallPosition =GetXY(position);
            if(!IsPositionInsideGrid(wallPosition)){
                continue;
            }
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
            if(!IsPositionInsideGrid(setPosition)){
                continue;
            }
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
            if(!IsPositionInsideGrid(setPosition)){
                continue;
            }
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
        public int searchId;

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
            NativeArray<byte> openFlags = new NativeArray<byte>(pathNodeArray.Length, Allocator.Temp);
            NativeArray<byte> closedFlags = new NativeArray<byte>(pathNodeArray.Length, Allocator.Temp);

            PathNode startNode = pathNodeArray[CalculateIndex(startPosition.x, startPosition.y, gridSize.x)];
            PrepareNode(ref startNode, endPosition);
            startNode.gCost = 0;
            startNode.CalculateFCost();
            pathNodeArray[startNode.index] = startNode;

            NativeList<int> openHeap = new NativeList<int>(Allocator.Temp);

            HeapAdd(ref openHeap, startNode.index, pathNodeArray);
            openFlags[startNode.index] = 1;

            while (openHeap.Length > 0) {
                int currentNodeIndex = HeapPopMin(ref openHeap, pathNodeArray);
                PathNode currentNode = pathNodeArray[currentNodeIndex];

                if (currentNodeIndex == endNodeIndex) {
                    // Reached our destination!
                    break;
                }
                openFlags[currentNodeIndex] = 0;

                closedFlags[currentNodeIndex] = 1;

                for (int i = 0; i < neighbourOffsetArray.Length; i++) {
                    int2 neighbourOffset = neighbourOffsetArray[i];
                    int2 neighbourPosition = new int2(currentNode.x + neighbourOffset.x, currentNode.y + neighbourOffset.y);

                    if (!IsPositionInsideGrid(neighbourPosition, gridSize)) {
                        // Neighbour not valid position
                        continue;
                    }

                    int neighbourNodeIndex = CalculateIndex(neighbourPosition.x, neighbourPosition.y, gridSize.x);

                    if (closedFlags[neighbourNodeIndex] != 0) {
                        // Already searched this node
                        continue;
                    }

                    PathNode neighbourNode = pathNodeArray[neighbourNodeIndex];
                    PrepareNode(ref neighbourNode, endPosition);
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

		                if (openFlags[neighbourNode.index] == 0) {
			                HeapAdd(ref openHeap, neighbourNode.index, pathNodeArray);
                            openFlags[neighbourNode.index] = 1;
		                } else {
                            HeapifyUp(ref openHeap, neighbourNode.heapIndex, pathNodeArray);
		                }
	                }

                }
            }

            PathNode endNode = pathNodeArray[endNodeIndex];
            PrepareNode(ref endNode, endPosition);
            if (endNode.cameFromNodeIndex == -1) {
                // Didn't find a path!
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
            openHeap.Dispose();
            openFlags.Dispose();
            closedFlags.Dispose();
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

        private void PrepareNode(ref PathNode pathNode, int2 targetPosition) {
            if (pathNode.searchId == searchId) {
                return;
            }

            pathNode.searchId = searchId;
            pathNode.gCost = 1000000;
            pathNode.hCost = CalculateDistanceCost(new int2(pathNode.x, pathNode.y), targetPosition);
            pathNode.cameFromNodeIndex = -1;
            pathNode.heapIndex = -1;
            pathNode.CalculateFCost();
        }

        private void HeapAdd(ref NativeList<int> heap, int nodeIndex, NativeArray<PathNode> pathNodeArray) {
            heap.Add(nodeIndex);
            PathNode pathNode = pathNodeArray[nodeIndex];
            pathNode.heapIndex = heap.Length - 1;
            pathNodeArray[nodeIndex] = pathNode;
            HeapifyUp(ref heap, pathNode.heapIndex, pathNodeArray);
        }

        private int HeapPopMin(ref NativeList<int> heap, NativeArray<PathNode> pathNodeArray) {
            int minNodeIndex = heap[0];
            int lastHeapIndex = heap.Length - 1;
            int lastNodeIndex = heap[lastHeapIndex];

            heap.RemoveAt(lastHeapIndex);

            PathNode minNode = pathNodeArray[minNodeIndex];
            minNode.heapIndex = -1;
            pathNodeArray[minNodeIndex] = minNode;

            if (heap.Length > 0) {
                heap[0] = lastNodeIndex;
                PathNode lastNode = pathNodeArray[lastNodeIndex];
                lastNode.heapIndex = 0;
                pathNodeArray[lastNodeIndex] = lastNode;
                HeapifyDown(ref heap, 0, pathNodeArray);
            }

            return minNodeIndex;
        }

        private void HeapifyUp(ref NativeList<int> heap, int heapIndex, NativeArray<PathNode> pathNodeArray) {
            while (heapIndex > 0) {
                int parentIndex = (heapIndex - 1) / 2;
                if (CompareNodeCost(heap[heapIndex], heap[parentIndex], pathNodeArray) >= 0) {
                    break;
                }

                SwapHeapNodes(ref heap, heapIndex, parentIndex, pathNodeArray);
                heapIndex = parentIndex;
            }
        }

        private void HeapifyDown(ref NativeList<int> heap, int heapIndex, NativeArray<PathNode> pathNodeArray) {
            while (true) {
                int leftChildIndex = heapIndex * 2 + 1;
                if (leftChildIndex >= heap.Length) {
                    break;
                }

                int rightChildIndex = leftChildIndex + 1;
                int smallestChildIndex = leftChildIndex;
                if (rightChildIndex < heap.Length &&
                    CompareNodeCost(heap[rightChildIndex], heap[leftChildIndex], pathNodeArray) < 0) {
                    smallestChildIndex = rightChildIndex;
                }

                if (CompareNodeCost(heap[heapIndex], heap[smallestChildIndex], pathNodeArray) <= 0) {
                    break;
                }

                SwapHeapNodes(ref heap, heapIndex, smallestChildIndex, pathNodeArray);
                heapIndex = smallestChildIndex;
            }
        }

        private int CompareNodeCost(int leftNodeIndex, int rightNodeIndex, NativeArray<PathNode> pathNodeArray) {
            PathNode leftNode = pathNodeArray[leftNodeIndex];
            PathNode rightNode = pathNodeArray[rightNodeIndex];

            if (leftNode.fCost != rightNode.fCost) {
                return leftNode.fCost - rightNode.fCost;
            }

            return leftNode.hCost - rightNode.hCost;
        }

        private void SwapHeapNodes(ref NativeList<int> heap, int leftHeapIndex, int rightHeapIndex, NativeArray<PathNode> pathNodeArray) {
            int leftNodeIndex = heap[leftHeapIndex];
            int rightNodeIndex = heap[rightHeapIndex];
            heap[leftHeapIndex] = rightNodeIndex;
            heap[rightHeapIndex] = leftNodeIndex;

            PathNode leftNode = pathNodeArray[leftNodeIndex];
            leftNode.heapIndex = rightHeapIndex;
            pathNodeArray[leftNodeIndex] = leftNode;

            PathNode rightNode = pathNodeArray[rightNodeIndex];
            rightNode.heapIndex = leftHeapIndex;
            pathNodeArray[rightNodeIndex] = rightNode;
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
            public int searchId;
            public int heapIndex;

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

using UnityEngine;

public class Node : IHeapItem<Node>{
    
    public bool walkable;
    public Vector3 worldPosition;
    public int gridX;
    public int gridY;

    public int costSoFar;
    public int heurVal;
    public Node parent;
    int heapIndex;

    public Node(bool walkable, Vector3 worldPos, int gridX, int gridY){
        this.walkable = walkable;
        this.worldPosition = worldPos;
        this.gridX = gridX;
        this.gridY = gridY;
    }

    public int totalCost(){
        return costSoFar + heurVal;
    }

    public int HeapIndex{
        get;
        set;
    }

    public int CompareTo(Node nodeToCompare){
        int compare = totalCost().CompareTo(nodeToCompare.totalCost());
        if(compare == 0){
            compare = heurVal.CompareTo(nodeToCompare.heurVal);
        }

        return -compare;
    }
}

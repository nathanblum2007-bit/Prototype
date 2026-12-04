using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    public int health = 100;

    public Transform target;
    float speed = 10;
    Vector3[] path;
    int targetIndex;
    
    void Start()
    {
        PathRequestManager.RequestPath(transform.position, target.position, OnPathFound);
    }

    void Update()
    {
        if (health <= 0){
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision){
        if (collision.gameObject.tag == "Bullet"){
            health -= 10;
        }
    }

    public void OnPathFound(Vector3[] newPath, bool pathSuccessful) {
        if(pathSuccessful){
            path = newPath;
            StopCoroutine("FollowPath");
            StartCoroutine("FollowPath");
        }
    }

    IEnumerator FollowPath(){
        targetIndex = 0;
        Vector3 currentWaypoint = path[0];

        while(true){
            if(Vector3.Distance(transform.position, currentWaypoint) < 0.1f){
                targetIndex++;
                if(targetIndex >= path.Length){
                    yield break;
                }
                currentWaypoint = path[targetIndex];
            }
            transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, speed * Time.deltaTime);
            yield return null;
        }
    }

    public void OnDrawGizmos(){
        if(path != null){
            for(int i = targetIndex; i < path.Length; i++){
                Gizmos.color = Color.black;
                Gizmos.DrawCube(path[i], Vector3.one);

                if(i == targetIndex){
                    Gizmos.DrawLine(transform.position, path[i]);
                }else{
                    Gizmos.DrawLine(path[i-1], path[i]);
                }
            }
        }
    }
}

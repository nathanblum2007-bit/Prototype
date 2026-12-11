using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{

    const float pathUpdateMoveThreshold = 0.5f;
    const float minPathUpdateTime = 0.2f;

    public int health = 100;

    public Transform target;
    public float speed = 10;
    public float turnSpeed = 3;
    public float turnDst = 5;
    public float stoppingDst = 10;

    Path path;
    
    void Start()
    {
        StartCoroutine(UpdatePath());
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

    public void OnPathFound(Vector3[] waypoints, bool pathSuccessful) {
        if(pathSuccessful){
            path = new Path(waypoints, transform.position, turnDst, stoppingDst);
            StopCoroutine("FollowPath");
            StartCoroutine("FollowPath");
        }
    }

    IEnumerator UpdatePath(){

        if(Time.timeSinceLevelLoad < 0.3f){
            yield return new WaitForSeconds(0.3f);
        }
        PathRequestManager.RequestPath(transform.position, target.position, OnPathFound);
        float sqrMoveThreshold = pathUpdateMoveThreshold * pathUpdateMoveThreshold;
        Vector3 targetPosOld = target.position;

        while(true){
            yield return new WaitForSeconds(minPathUpdateTime);
            if((target.position - targetPosOld).sqrMagnitude > sqrMoveThreshold){
                PathRequestManager.RequestPath(transform.position, target.position, OnPathFound);
                targetPosOld = target.position;
            }
            
        }
    }

    IEnumerator FollowPath(){
        bool followingPath = true;
        int pathIndex = 0;
        transform.LookAt(new Vector3(path.lookPoints[0].x, transform.position.y, path.lookPoints[0].z));

        float speedPercent = 1;

        while(followingPath){
            Vector2 pos2D = new Vector2(transform.position.x, transform.position.z);
            while(path.turnBoundaries[pathIndex].HasCrossedLine(pos2D)){
                if(pathIndex == path.finishLineIndex){
                    followingPath = false;
                    break;
                }else{
                    pathIndex++;
                }
            }

            if(followingPath){

                if(pathIndex >= path.slowDownIndex && stoppingDst > 0){
                    speedPercent = path.turnBoundaries[path.finishLineIndex].DistanceFromPoint(pos2D) / stoppingDst;
                    if(speedPercent < 0.1f){
                        followingPath = false;
                    }
                }

                Vector3 dir = path.lookPoints[pathIndex] - transform.position;
                dir.y = 0;
                Quaternion targetRotation = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * turnSpeed);
                transform.Translate(Vector3.forward*Time.deltaTime*speed*speedPercent, Space.Self);
            }
            yield return null;
        }
    }

    public void OnDrawGizmos(){
        if(path != null){
            path.DrawWithGizmos();
        }
    }
}

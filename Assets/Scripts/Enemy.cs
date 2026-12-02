using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 100;
    
    void Start()
    {
        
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
}

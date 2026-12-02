using UnityEngine;
using System.Collections;

public class Gun : MonoBehaviour
{
    public GunSO gun;
    public float reloadTime;
    public float fireRate;
    public int magSize;

    public GameObject bullet;
    public Transform bulletSpawnPoint;

    public GameObject droppedWeapon;

    public float recoilDistance;
    public float recoilSpeed;

    private int currentAmmo;
    private bool isReloading;
    private float nextTimeToFire;

    private Quaternion initialRotation;
    private Vector3 initialPosition;
    private Vector3 reloadRotationOffset = new Vector3(27, 17, 17);

    void Awake(){
        reloadTime = gun.reloadTime;
        fireRate = gun.fireRate;
        magSize = gun.magSize;

        bullet = gun.bulletPrefab;

        droppedWeapon = gun.groundPrefab;

        recoilDistance = gun.recoilDistance;
        recoilSpeed = gun.recoilSpeed;
    }

    void Start()
    {
        currentAmmo = magSize;
        initialRotation = transform.localRotation;
        initialPosition = transform.localPosition;
    }

    public void Shoot(){
        if (isReloading) return;
        if(Time.time < nextTimeToFire) return;

        if (currentAmmo <= 0){
            StartCoroutine(Reload());
            return;
        }

        nextTimeToFire = Time.time + fireRate;
        currentAmmo --;

        Quaternion adjustedRotation = bulletSpawnPoint.rotation * Quaternion.Euler(-3f, -1.5f, 0f);

        Instantiate(bullet, bulletSpawnPoint.position, adjustedRotation);

        StopCoroutine(nameof(Recoil));
        StartCoroutine(nameof(Recoil));


    }

    IEnumerator Reload(){
        isReloading = true;

        Quaternion targetRotation = Quaternion.Euler(initialRotation.eulerAngles + reloadRotationOffset);
        float halfReload = reloadTime / 2f;
        float t = 0f;

        while(t < halfReload){
            t += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(initialRotation, targetRotation, t / halfReload);
            yield return null;
        }

        t = 0f;

        while(t < halfReload){
            t += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(targetRotation, initialRotation, t / halfReload);
            yield return null;
        }  

        currentAmmo = magSize;
        isReloading = false;

        transform.localRotation = initialRotation;

    }

    public void TryReload(){
        if(isReloading) return;
        if(currentAmmo == magSize) return;

        StartCoroutine(Reload());
    }

    private IEnumerator Recoil(){
        Vector3 recoilTarget = initialPosition + new Vector3(0, 0, -recoilDistance);
        float t = 0f;

        while(t < 1){
            t += Time.deltaTime * recoilSpeed;
            transform.localPosition = Vector3.Lerp(initialPosition, recoilTarget, t);
            yield return null;
        }
        t = 0;

        while(t < 1){
            t += Time.deltaTime * recoilSpeed;
            transform.localPosition = Vector3.Lerp(recoilTarget, initialPosition, t);
            yield return null;
        }

        transform.localPosition = initialPosition;
    }

    public void Drop(){
        Instantiate(droppedWeapon, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
 
using UnityEngine;

[CreateAssetMenu(fileName = "NewGunData", menuName = "Guns/Gun Data")]
public class GunSO : ScriptableObject
{
    public string gunName;
    public GameObject groundPrefab;
    public GameObject bulletPrefab;

    [Range(0f, 1f)]
    public float moveSpeed;

    [Range(0f, 1f)]
    public float bloom;

    public float fireRate;
    public int magSize;
    public float reloadTime;

    public float recoilDistance;
    public float recoilSpeed;
}

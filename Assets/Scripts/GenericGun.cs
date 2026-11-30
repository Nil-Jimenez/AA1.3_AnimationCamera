using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

public class GenericGun : MonoBehaviour
{
    [Header("Weapon")]
    public int clipMax = 30;
    public int clipCurrent = 30;
    public bool automatic = true;
    [Min(1f/60f)]
    public float fireRate = 0.1f;
    public float reloadTime = 0.5f;
    [Header("Firing")]
    public UnityEvent onFire;
    public Transform firePoint;
    public Projectile bullet;
    [Header("Animation")]
    public float positionRecover;
    public float rotationRecover;
    public Vector3 knockbackPosition;
    public Vector3 knockbackRotation;
    Vector3 originalPosition;
    Quaternion originalRotation;

    [Header("Aputnado real")]
    public RectTransform realAimUI;
    public Vector3 AimPoint { get; private set; }
    public float aimMaxDistance = 100f;
    public Camera cam;
    public LayerMask aimLayers;

    [Header("Pool")]
    public bool collectionCheck = true;  
    public int defaultCapacity = 30;
    public int maxSize = 100;
    IObjectPool<Projectile> bulletPool;

    InputSystem_Actions input;

    float nextFireTime;
    bool reloading;

    void Awake()
    {
        bulletPool = new ObjectPool<Projectile>(CreateBullet, OnGetBullet, OnReleaseBullet, OnDestroyBullet, collectionCheck, defaultCapacity, maxSize);

        var temp = new List<Projectile>();
        for (int i = 0; i < defaultCapacity; i++) temp.Add(bulletPool.Get());
        foreach (var p in temp) bulletPool.Release(p);
    }

    private void Start()
    {
        input = new InputSystem_Actions();
        input.Enable();
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
    }

    void Update()
    {
        bool fireType = automatic ? input.Player.Attack.IsPressed() : input.Player.Attack.WasPressedThisFrame();

        if (fireType && !reloading && Time.time >= nextFireTime)
        {
            if (clipCurrent > 0)
            {
                Fire();

            }
            else
            {
                StartCoroutine(Reload_Coroutine());

            }
        }

        //lerp para volver a la pose original despues del retroceso 
        transform.localPosition = Vector3.Lerp(transform.localPosition, originalPosition, positionRecover * Time.deltaTime);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, originalRotation, rotationRecover * Time.deltaTime);

        //calcular exactamente el punto donde impacta la bala
        if (Physics.Raycast(firePoint.position, firePoint.forward, out RaycastHit hit, aimMaxDistance, aimLayers, QueryTriggerInteraction.Ignore))
        {
            AimPoint = hit.point;
        }
        else
        {
            AimPoint = firePoint.position + firePoint.forward * aimMaxDistance;
        }

        //colocar l amira de la ui en el punto de disparo
        Vector3 screenPos = cam.WorldToScreenPoint(AimPoint);
      
        realAimUI.position = screenPos;

    }

    //callbacks del pool
    Projectile CreateBullet()
    {
        Projectile p = Instantiate(bullet);
        p.Pool = bulletPool;
        return p;
    }

    void OnGetBullet(Projectile p) => p.gameObject.SetActive(true);
    void OnReleaseBullet(Projectile p) => p.gameObject.SetActive(false);
    void OnDestroyBullet(Projectile p) => Destroy(p.gameObject);


    public void Fire()
    {
        nextFireTime = Time.time + fireRate;
        clipCurrent--;

        Projectile p = bulletPool.Get();
        p.Launch(firePoint.position, firePoint.rotation);

        onFire.Invoke();
        StartCoroutine(Knockback_Corutine());
    }


    //retroceso aleatorio en la posicion y rotacion de arma
    IEnumerator Knockback_Corutine()
    {
        yield return null;
        transform.localPosition -= new Vector3(Random.Range(-knockbackPosition.x, knockbackPosition.x), Random.Range(0, knockbackPosition.y), Random.Range(-knockbackPosition.z, -knockbackPosition.z * .5f));
        transform.localEulerAngles -= new Vector3(Random.Range(knockbackRotation.x * 0.5f, knockbackRotation.x), Random.Range(-knockbackRotation.y, knockbackRotation.y), Random.Range(-knockbackRotation.z, knockbackRotation.z));
    }

    IEnumerator Reload_Coroutine()
    {
        reloading = true;
        yield return new WaitForSeconds(reloadTime);
        clipCurrent = clipMax;
        reloading = false;
    }
}

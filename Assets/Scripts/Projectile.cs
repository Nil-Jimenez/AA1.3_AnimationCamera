using UnityEngine;
using UnityEngine.Pool;

[DisallowMultipleComponent]
public class Projectile : MonoBehaviour
{
    public float disappearTime = 5f;
    public Vector3 forceMin = new Vector3(-1, -1, 50);
    public Vector3 forceMax = new Vector3(1, 1, 100);
    public LayerMask layers;
    public float collisionForceMultiplier = 2f;
    public float radius = .1f;
    private Rigidbody rb;

    public GameObject BulletDecal;

    public IObjectPool<Projectile> Pool { get; set; }

    Vector3 lastPos;
    float despawnTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    //se ejecuta una vez y se reultiliza la misma bala
    public void Launch(Vector3 position, Quaternion rotation)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.SetPositionAndRotation(position, rotation);
        rb.position = position;
        rb.rotation = rotation;

        lastPos = position;
        despawnTime = Time.time + disappearTime;

        Vector3 localForce = new Vector3(
            Random.Range(forceMin.x, forceMax.x),
            Random.Range(forceMin.y, forceMax.y),
            Random.Range(forceMin.z, forceMax.z));

        rb.AddForce(rotation * localForce);
    }

    void FixedUpdate()
    {
        if (Time.time >= despawnTime)
        {
            ReleaseSelf();
            return;
        }

        //detectar impacto con un spherecast que va desde la posicion anterior a la actual
        Vector3 dir = transform.position - lastPos;
        Debug.DrawRay(lastPos, dir, Color.blue, disappearTime);

        if (Physics.SphereCast(lastPos, radius, dir, out RaycastHit hit, dir.magnitude, layers))
        {
            Hitted(hit);
            return; 
        }

        lastPos = transform.position;
    }

    void Hitted(RaycastHit hit)
    {
        if (hit.rigidbody)
            hit.rigidbody.AddForceAtPosition(rb.linearVelocity * rb.mass * collisionForceMultiplier, hit.point);

        Vector3 holePosition = hit.point + hit.normal * 0.01f;
        Quaternion holeRotation = Quaternion.LookRotation(hit.normal);

        Destroy(Instantiate(BulletDecal, holePosition, holeRotation, hit.transform), 15f);

        ReleaseSelf();
    }


    //devuelve la bala al pool
    void ReleaseSelf()
    {
        if (Pool != null) Pool.Release(this);
        else Destroy(gameObject); 
    }
}
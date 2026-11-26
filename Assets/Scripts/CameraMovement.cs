using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Transform player;     
    [SerializeField] private Transform cam;         

    [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 1.6f, 0f); 

    [SerializeField] private float sensibilidadX = 10f;
    [SerializeField] private float sensibilidadY = 10f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 70f;

    [SerializeField] private float dist = 4f;            
    [SerializeField] private float shoulderOffset = 0.7f; 
    [SerializeField] private float recoverSpeed = 4f;     

    [SerializeField] private float sphereRadius = 0.3f;
    [SerializeField] private LayerMask hitLayers;

    private float xCam;
    private float yCam = 15f;
    private float currentDist;   
    private RaycastHit hit;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        currentDist = 1f;
        xCam = player != null ? player.eulerAngles.y : 0f;
    }

    private void LateUpdate()
    {
        if (player == null) return;

        transform.position = player.position + pivotOffset;
        
        //lectura de input y calculo de rotacion
        Vector2 input = Mouse.current.delta.ReadValue();
        xCam += input.x * sensibilidadX * Time.deltaTime;
        yCam -= input.y * sensibilidadY * Time.deltaTime;
        yCam = Mathf.Clamp(yCam, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(yCam, xCam, 0f);

        // posicion desplazada 
        Vector3 idealPos = transform.position - transform.forward * dist + transform.right * shoulderOffset;

        Vector3 dir = idealPos - transform.position;
        float maxDistance = dir.magnitude;
        dir /= maxDistance;

        //si hay obstaculo coloca la camara en el punto de impacto usando spherecast
        float targetFraction;
        if (Physics.SphereCast(transform.position, sphereRadius, dir, out hit, maxDistance, hitLayers))
        {
            targetFraction = hit.distance / maxDistance;
            currentDist = targetFraction;
            Debug.DrawLine(transform.position, transform.position + dir * hit.distance, Color.green);
        }
        else
        {
            currentDist = Mathf.Lerp(currentDist, 1f, recoverSpeed * Time.deltaTime);
            Debug.DrawRay(transform.position, dir * maxDistance * currentDist, Color.red);
        }

        cam.position = transform.position + dir * (maxDistance * currentDist);
        cam.rotation = transform.rotation;
    }
}
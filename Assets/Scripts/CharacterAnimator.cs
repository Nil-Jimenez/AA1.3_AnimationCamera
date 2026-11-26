
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class CharacterAnimator : MonoBehaviour
{
    public GroundDetector gd;
    public CharacterMover cm;
    public Camera cam;
    Animator anim;
    public float rotationScale;
    public Transform gunPivot;
    public Transform gunRightHand;
    public Transform gunLeftHand;
    [SerializeField, Range(0f, 1f)] private float headWeight = 1f;
    [SerializeField, Range(0f, 1f)] private float handWeight = 1f;


    [Range(0f, 1f)]
    public float lookAtMaxAngle = 0.5f;
    public RaycastLookAt cameraLookAt;
    public float lookAtSpeed = 10;
    Vector3 lookat;

    private void Start()
    {
        anim = GetComponent<Animator>();
        if(cam == null)
        {
            cam = Camera.main;
        }

        lookat = cameraLookAt.lookingAt;
    }
    void Update()
    {
        anim.SetFloat("Sideways", cm.velocity.x);
        anim.SetFloat("Upwards", cm.velocity.y);
        anim.SetFloat("Forward", cm.velocity.z);
        anim.SetFloat("Rotation", cm.velocityAngular * rotationScale);
        anim.SetBool("Grounded", gd.grounded);

        FixLookat();

        gunPivot.LookAt(lookat);
    }

    private void FixLookat()
    {
        lookat = Vector3.Lerp(lookat, cameraLookAt.lookingAt, lookAtSpeed * Time.deltaTime);

        Vector3 forwardLookAt = (lookat - cameraLookAt.transform.position).normalized;
        float dot = Vector3.Dot(forwardLookAt, transform.forward);
        if (dot < lookAtMaxAngle)
        {
            Vector3 axis = Vector3.Cross(forwardLookAt, transform.forward);
            float angle = Vector3.SignedAngle(forwardLookAt, transform.forward, axis);
            float distance = Vector3.Distance(lookat, cameraLookAt.transform.position);
            float maxAngle = Mathf.Acos(lookAtMaxAngle) * Mathf.Rad2Deg;
            forwardLookAt = Quaternion.AngleAxis(angle > 0 ? -maxAngle : maxAngle, axis) * transform.forward;
            lookat = cameraLookAt.transform.position + forwardLookAt * distance;
        }
    }

    private void OnAnimatorIK(int layerIndex)
    {
        // Cabeza
        if (gunPivot != null)
        {
            anim.SetLookAtWeight(headWeight, 0.2f, 1f, 1f, 0.5f);
            anim.SetLookAtPosition(gunPivot.position);
        }

        // Manos
        SetHandIK(AvatarIKGoal.RightHand, gunRightHand);
        SetHandIK(AvatarIKGoal.LeftHand, gunLeftHand);
    }

    private void SetHandIK(AvatarIKGoal goal, Transform grip)
    {
        if (grip == null)
        {
            anim.SetIKPositionWeight(goal, 0f);
            anim.SetIKRotationWeight(goal, 0f);
            return;
        }

        anim.SetIKPositionWeight(goal, handWeight);
        anim.SetIKRotationWeight(goal, handWeight);
        anim.SetIKPosition(goal, grip.position);
        anim.SetIKRotation(goal, grip.rotation);
    }
}

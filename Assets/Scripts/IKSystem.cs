using UnityEngine;

public class IKSystem : MonoBehaviour
{
    Animator anim;

    public Transform headTarget;
    public Transform rightHandTarget;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnAnimatorIK(int layerIndex)
    {
        anim.SetLookAtPosition(headTarget.position);
        anim.SetLookAtWeight(1, 0.5f, 1);

        anim.SetIKPosition(AvatarIKGoal.RightHand, rightHandTarget.position);
        anim.SetIKRotation(AvatarIKGoal.RightHand, rightHandTarget.rotation);
        anim.SetIKPositionWeight(AvatarIKGoal.RightHand, 1);
        anim.SetIKRotationWeight(AvatarIKGoal.RightHand, 1);

    }
}

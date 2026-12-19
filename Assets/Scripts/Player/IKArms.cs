using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class IKArms : MonoBehaviour
{
    [SerializeField] TwoBoneIKConstraint leftArm;
    [SerializeField] TwoBoneIKConstraint rightArm;
    List<Transform> jointsLeft = new List<Transform>();
    List<Transform> jointsRight = new List<Transform>();
    [SerializeField] int numberOfIterations = 10;
    PlayerController playerController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = GetComponentInParent<PlayerController>();
        jointsLeft.Add(leftArm.data.root);
        jointsLeft.Add(leftArm.data.mid);
        jointsLeft.Add(leftArm.data.tip);
        jointsRight.Add(rightArm.data.root);
        jointsRight.Add(rightArm.data.mid);
        jointsRight.Add(rightArm.data.tip);
        leftArm.weight = 0;
        rightArm.weight = 0;
        StartCoroutine(IKLoop());
    }
    IEnumerator IKLoop()
    {
        while (true)
        {
            if(playerController.currentPlayerState != PlayerStates.LedgeGrab)
                yield return null;
            if (leftArm.weight > 0)
            {
                for (int i = 0; i < numberOfIterations; i++)
                {
                    for (int j = 0; j < jointsLeft.Count - 2; j++)
                    {
                        Transform articulacion = jointsLeft[j];
                        Vector3 vTarget = (leftArm.data.target.position - jointsLeft[j].position).normalized;
                        Vector3 vPunta = (jointsLeft[jointsLeft.Count - 1].position - jointsLeft[j].position).normalized;
                        Vector3 axisRotation = Vector3.Cross(vPunta.normalized, vTarget.normalized);
                        float angle = Mathf.Acos(Vector3.Dot(vPunta, vTarget));

                        articulacion.Rotate(axisRotation, angle);
                    }
                }
                if (Vector3.Distance(leftArm.data.target.position, jointsLeft[jointsLeft.Count - 1].position) < 0.01f)
                {
                    SetLeftArmWeight(false);
                }
            }
            if (rightArm.weight > 0)
            {
                for (int i = 0; i < numberOfIterations; i++)
                {
                    for (int j = 0; j < jointsRight.Count - 2; j++)
                    {
                        Transform articulacion = jointsRight[j];
                        Vector3 vTarget = (rightArm.data.target.position - jointsRight[j].position).normalized;
                        Vector3 vPunta = (jointsRight[jointsRight.Count - 1].position - jointsRight[j].position).normalized;
                        Vector3 axisRotation = Vector3.Cross(vPunta.normalized, vTarget.normalized);
                        float angle = Mathf.Acos(Vector3.Dot(vPunta, vTarget));

                        articulacion.Rotate(axisRotation, angle);
                    }
                }
                if (Vector3.Distance(rightArm.data.target.position, jointsRight[jointsRight.Count - 1].position) < 0.01f)
                {
                    SetRightArmWeight(false);
                }
            }
            yield return null;
        }
    }
    public void SetLeftArmWeight(bool isArmGrabbing)
    {
        if (isArmGrabbing)
        {
            leftArm.weight = 1;
        }
        else 
        {
            leftArm.weight = 0;
        }
    }
    public void SetRightArmWeight(bool isArmGrabbing)
    {
        if (isArmGrabbing)
        {
            rightArm.weight = 1;
        }
        else
        {
            rightArm.weight = 0;
        }
    }
}

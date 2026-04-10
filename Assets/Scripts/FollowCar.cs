using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCar : MonoBehaviour
{
    public Transform carTransform;
    public Transform cameraPointtransform;

    void LateUpdate()   
    {
        // Smooth position instead of direct snap
        transform.position = Vector3.Lerp(
            transform.position,
            cameraPointtransform.position,
            5f * Time.deltaTime
        );

        transform.LookAt(carTransform);
    }
}
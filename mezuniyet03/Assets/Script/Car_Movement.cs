using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car_Movement : MonoBehaviour
{
    
    public float motorForce = 1500f;
    public float brakeForce = 3000f;
    public float maxSteerAngle = 30f;
    public float antiRollForce = 5000f;
    public WheelCollider frontLeft, frontRight;
    public WheelCollider rearLeft, rearRight;
    public Transform frontLeftMesh, frontRightMesh;
    public Transform rearLeftMesh, rearRightMesh;
    float moveInput;
    float steerInput;
    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -0.7f, 0); 
    }
    void FixedUpdate()
    {
        moveInput = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");

        Motor();
        Steering();
        HandleBraking();
        AntiRoll(frontLeft, frontRight);
        AntiRoll(rearLeft, rearRight);
        UpdateWheelPose(frontLeft, frontLeftMesh);
        UpdateWheelPose(frontRight, frontRightMesh);
        UpdateWheelPose(rearLeft, rearLeftMesh);
        UpdateWheelPose(rearRight, rearRightMesh);
    }

    void Motor()
    {
        float motor = moveInput * motorForce;
        rearLeft.motorTorque = motor;
        rearRight.motorTorque = motor;
    }

    void Steering()
    {
        float steer = steerInput * maxSteerAngle;
        frontLeft.steerAngle = steer;
        frontRight.steerAngle = steer;
    }

    void HandleBraking()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            ApplyBrake(brakeForce);
        }
        else
        {
            ApplyBrake(0);
        }
    }

    void ApplyBrake(float force)
    {
        frontLeft.brakeTorque = force;
        frontRight.brakeTorque = force;
        rearLeft.brakeTorque = force;
        rearRight.brakeTorque = force;
    }

    void AntiRoll(WheelCollider left, WheelCollider right)
    {
        WheelHit hit;
        float travelL = 1f;
        float travelR = 1f;

        if (left.GetGroundHit(out hit))
            travelL = (-left.transform.InverseTransformPoint(hit.point).y - left.radius) / left.suspensionDistance;

        if (right.GetGroundHit(out hit))
            travelR = (-right.transform.InverseTransformPoint(hit.point).y - right.radius) / right.suspensionDistance;

        float antiRoll = (travelL - travelR) * antiRollForce;

        if (left.GetGroundHit(out hit))
            rb.AddForceAtPosition(left.transform.up * -antiRoll, left.transform.position);

        if (right.GetGroundHit(out hit))
            rb.AddForceAtPosition(right.transform.up * antiRoll, right.transform.position);
    }

    void UpdateWheelPose(WheelCollider collider, Transform mesh)
    {
        Vector3 pos;
        Quaternion quat;
        collider.GetWorldPose(out pos, out quat);
        mesh.position = pos;
        mesh.rotation = quat;
    }
}
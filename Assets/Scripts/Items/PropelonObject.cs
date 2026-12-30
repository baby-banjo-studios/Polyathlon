using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PropelonObject : MelonObject 
{
    [SerializeField]
    protected PropellerRotate propeller;
    
    [SerializeField]protected float selfRotRate = 30f;
    [SerializeField]
    protected float speed = 10f;
    [SerializeField] 
    private float maxDistancePredict = 100;
    [SerializeField] 
    private float minDistancePredict = 5;
    [SerializeField]
    protected float maxTimePrediction = 5f;
    protected Vector3 predictedPos;
    protected bool active = true;
    [SerializeField]
    protected float windDownTime = 5f;
    protected RaceDataRecorder raceDataRecorder;
    protected RecordableProp recordableProp;

    protected override void Awake()
    {
        base.Awake();
        raceDataRecorder = FindAnyObjectByType<RaceDataRecorder>();
        recordableProp = GetComponent<RecordableProp>();
    }

    protected override void Start()
    {
        base.Start();
        if (source != null)
        {
            speed = speed + source.linearVelocity.magnitude;
        }
    }

    private void Update()
    {       
        if (active)
        {
            rb.linearVelocity = transform.forward * speed;

            if (target != null)
            {
                float leadTimePercentage = Mathf.InverseLerp(minDistancePredict, maxDistancePredict, Vector3.Distance(transform.position, target.transform.position));
                PredictMovement(leadTimePercentage);
                RotateToTarget();
            }
        }
    }    
    
    protected override void OnCollisionEnter(Collision other)
    {
        base.OnCollisionEnter(other);
        
        if (active)
        {
            active = false;
            rb.useGravity = true;
            propeller.WindDown();
            raceDataRecorder?.RecordEventData(new ProjectileImpactEvent(0, Time.time, recordableProp.RecordReplayId));
        }
    }

    private void PredictMovement(float leadTimePercentage)
    {
        float predictionTime = Mathf.Lerp(0, maxTimePrediction, leadTimePercentage);
        predictedPos = target.position + (Vector3.up * 1.5f) + target.linearVelocity * predictionTime;
    }

    private void RotateToTarget()
    {
        Vector3 heading = predictedPos - transform.position;
        Quaternion rotation = Quaternion.LookRotation(heading);
        rb.MoveRotation(Quaternion.RotateTowards(transform.rotation, rotation, selfRotRate * Time.deltaTime));
    }

    private void OnDrawGizmos() {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, predictedPos);
            Gizmos.DrawSphere(predictedPos, 0.1f);
    }
}
using UnityEngine;

[CreateAssetMenu(fileName = "SentinelStateSO", menuName = "Meerkat States/Sentinel State")]
public class SentinelStateSO : StateSO
{
    
    [SerializeField]
    [Tooltip("How long to wait to recalculate view per second. Default is every frame (1/60=0.016 seconds).")]
    private float viewRecalculation = 0.016f;
    
    [SerializeField]
    [Tooltip("Max random rotation impulse (to be added to rotation velocity) when no predator is visible. Basically when predator isn't visible, the meerkat turns around randomly to check it's blind angles. You can think of this as a maximum allowed turn in a time unit.")]
    private float maxRandomRotationImpulse = 5f;


    public override void OnEnable()
    {
        base.OnEnable();
        stateName = "Sentinel";
    }

    protected override void onEnter(Entity entity)
    {
        entity.velocityVector = Vector3.zero;
        entity.ViewRecalculation = viewRecalculation;
    }

    protected override void onUpdate(Entity entity)
    {
        if (entity is not Meerkat m) return;
        
        
        CT callType;
        float t = Time.time - m.PredatorSeen;
        if (t < 10)
        {
            // ? - if predator was seen recently, rotate to face the position it was last seen
            m.FaceTowards(m.threatPosition);
            // - give alarm call
            callType = CT.alarm;
        }else {
            // ? - random rotation to explore
            m.AddRotationImpulse(Random.Range(-maxRandomRotationImpulse, maxRandomRotationImpulse));
            if (t < 60){
                // - give long call
                callType = CT.longSentinel;
            }else
            {
                // - give short call
                callType = CT.longSentinel;
            }
        }
        m.MakeCall(new Call(callType, m.transform.position, Vector3.zero,m.callerId, false));

    }

    protected override void onExit(Entity entity)
    {
        // reset to default value
        // which at the time of writing this comment is once every sec
        entity.ResetViewRecalc();
    }

}
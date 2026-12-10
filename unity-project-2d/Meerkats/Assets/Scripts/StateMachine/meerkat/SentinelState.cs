using UnityEngine;


public class SentinelState : MState
{
    private float viewRecalculation;
    private float maxRandomRotationImpulse;
    
    public SentinelState(float EnergyDecay, float viewRecalculation, float maxRandomRotationImpulse) : base(EnergyDecay)
    {
        // - extra parameters
        this.viewRecalculation = viewRecalculation;
        this.maxRandomRotationImpulse = maxRandomRotationImpulse;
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
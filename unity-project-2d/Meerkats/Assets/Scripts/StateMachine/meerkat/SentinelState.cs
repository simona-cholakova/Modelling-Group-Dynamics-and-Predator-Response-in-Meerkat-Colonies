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
        entity.viewRecalculation = viewRecalculation;
    }

    protected override void onUpdate(Entity entity)
    {
        if (entity is not Meerkat m) return;
        
        Call call;
        float angularForce;
        float t = Time.time - m.PredatorSeen;
        if (t < 10)
        {
            // ? - if predator was seen recently, rotate to face the position it was last seen
            m.FaceTowards(m.threatPosition);
            // - give alarm call
            call = new Call(CT.alarm, m.transform.position, Vector3.zero);
        }else {
            // ? - random rotation to explore
            m.AddRotationImpulse(Random.Range(-maxRandomRotationImpulse, maxRandomRotationImpulse));
            if (t < 60){
                // - give long call
                call = new Call(CT.longSentinel, m.transform.position, Vector3.zero);
            }else
            {
                // - give short call
                call = new Call(CT.shortSentinel, m.transform.position, Vector3.zero);
            }
        }
        m.MakeCall(call);

    }

    protected override void onExit(Entity entity)
    {
        // reset to default value
        // which at the time of writing this comment is once every sec
        entity.ResetViewRecalc();
    }

}
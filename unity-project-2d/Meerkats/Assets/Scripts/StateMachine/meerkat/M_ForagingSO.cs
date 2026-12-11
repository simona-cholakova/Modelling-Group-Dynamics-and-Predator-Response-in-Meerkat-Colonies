

using UnityEngine;

[CreateAssetMenu(fileName = "ForagingStateSO", menuName = "Meerkat States/Foraging State")]
public class M_ForagingSO : StateSO {

    [SerializeField]
    [Tooltip("How much is too close for spacing with other meerkats")]
    private float closeLimit = 2;

    
    [SerializeField]
    [Tooltip("How much is too far for spacing with other meerkats")]
    private float farLimit = 10;


    [SerializeField]
    [Tooltip("Maximum random turn per second when exploring in radians, note 0.35 radians ~ 20 degrees")]
    private float maxTurn = 0.35f;


    [SerializeField]
    [Tooltip("How long to wait (seconds) until trying to dig again")]
    private float digCooldown = 3f;


    [SerializeField]
    [Tooltip("how strong the turns should be - closer to 0, less turns -> straighter path. If it's bigger than 1 it will turn more than above allowed maxTurn per second.")]
    private float wanderJitter = 0.5f;

    
    [SerializeField]
    [Tooltip("how much to align with neighbours")]
    private float alignmentRate = 1.5f;


    [SerializeField]
    [Tooltip("Max from previous velocity to new velocity vector (steer).")]
    private float maxSteer = 2f;        // changing from previous velocity to new velocity vector
    [SerializeField]
    [Tooltip("Max speed in this state")]
    private float maxSpeed = 3f;


    public override void OnEnable()
    {
        base.OnEnable();
        stateName = "Foraging";
    }

    protected override void onEnter(Entity entity)
    {
        if(entity is not Meerkat m) return; 
        m.failedDigs = 0;
        // reset failed dig counter for foraging patience
        // related to how long to try until giving up
        // and moving to another location

        m.SendCallNow(CT.foragingCall);
    }

    protected override void onExit(Entity entity)
    {
        entity.velocityVector = Vector3.zero;
    }

    protected override void onUpdate(Entity entity)
    {
        if(entity is not Meerkat m)return;

        Vector2 currentPos = m.transform.position;
        Vector2 prevVelocity = m.velocityVector;


        Vector2 spacing = Vector2.zero;
        Vector2 alignment = Vector2.zero;

        int cnt = 0;
        // todo - maybe use time as weight?
        foreach (var (time, call) in m.recentCallers.Values)
        {
            Vector2 diff = currentPos - (Vector2)call.pos;
            float distance = diff.magnitude;

            if(distance < closeLimit)
            {
                // * - repulsive force from too close meerkats
                spacing += diff.normalized * (closeLimit - distance) / closeLimit;
                
            } else if (distance > farLimit)
            {
                // * - attractive force towards too far meerkats
                spacing -= diff.normalized * Mathf.Min((distance - farLimit) / farLimit, 1f);
            }
            
            
            // ? alignment with the groups
            // todo - swap below with the direction inferred by the last 2 successive calls, assuming they were recent if not there is no direction to be inferred
            alignment += (Vector2)call.direction.normalized;


            cnt++;
        }
        if(cnt > 0) spacing /= cnt;
        
        float dt = Time.deltaTime; 

        // * - add some random heading
        m.wanderHeading += Random.Range(-maxTurn, maxTurn) * dt * wanderJitter;

        // adjust heading to align with group
        if (alignment.sqrMagnitude > 1e-4f)
        {
            float avg = Mathf.Atan2(alignment.y, alignment.x);
            float delta = Mathf.DeltaAngle(m.wanderHeading * Mathf.Rad2Deg, avg * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            m.wanderHeading += delta * Mathf.Clamp01(alignmentRate * dt);
        }
        
        // direction of wandering, adjusted with possibly group alignment
        Vector2 wanderDir = new Vector2(Mathf.Cos(m.wanderHeading), Mathf.Sin(m.wanderHeading));
        

        // Debug.Log($"Spacing: {spacing}");

        // todo use wander weight and spacing weight, instead of constants
        Vector2 desired = 1f * wanderDir + 2f * spacing;
        // normalize if it's big enough, else leave it to zero
        desired = desired.sqrMagnitude > 1e-6f ? desired.normalized : Vector2.zero;        
        
        // steering from previous velocity to new
        Vector2 steer = Vector2.ClampMagnitude(desired - prevVelocity, maxSteer);
        Vector2 newVelocity = Vector2.ClampMagnitude(m.velocityVector + (Vector3)steer * dt, maxSpeed);
        
        m.velocityVector = (Vector3) newVelocity;


        // todo - digging
        // todo - some random probability that a meerkat will start digging
        // todo - should grow with the time spent since last digging or start of foraging
        if(m.timeSinceLastDig >= digCooldown && Random.Range(0f, 1f) < 0.8f)
        {
            // the random is so that it doesn't automatically dig whenever possible
            // though 80% is so that it doesn't wait too much
            m.Dig();
            // todo - make the meerkat stationary for a few secs while it digs
        }

        if (m.tryMoveCall)
        {
            m.MakeCall(new Call(CT.movingCall, Vector3.zero, Vector3.zero, m.callerId, false));
        }
    }
}
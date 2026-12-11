using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Entity : MonoBehaviour
{
    // stuff every entity should have


    // velocity/rotation forces

    // VELOCITY variables
    // ? a state can set these values, but they are actually applied in here
    // ! if there are possible race conditions on velocityVector, consider how to implement safe locking s.t everything is applied correctly
    public Vector3 velocityVector;  // for moving/applying forces to entity from scripts
    
    public float wanderHeading;    // the direction the meerkat wants to go
    // random stuff, need something for when exploring
    // so that it's continous turn, not jitter around a single point
    // END VELOCITY variables

    // todo - refactor below to work with facing
    // ROTATION variables
    [SerializeField]
    [Tooltip("In degrees per second")]
    protected float MaxAngularVelocity = 360f;
    [SerializeField]
    [Tooltip("Rate of how fast the angular velocity (AV) decreases. Decrese is done by multiplying with e^(-rate)")]
    protected float AVDamping = 2f;

    [SerializeField]
    [Tooltip("Rate of how fast the angular force (AF) decreases. Decrese is done by multiplying with e^(-rate)")]
    protected float AFDamping = 3f;

    private float angularVelocity;  // degrees per second
    private float angularForce;     // degrees per second^2

    [SerializeField]
     private float facingStiffness = 60f;      // snappiness, when turning to face a specific direction/pos

    // END ROTATION variables

    //  end velocity/rotation forces

    // todo - disable/enable view recalculation
    // todo - for some states, ex. meerkat while digging

    // energy variables
    private float _energy;

    // todo - increase energy when consuming food by setting Energy, not _energy
    public float Energy {
        get {return _energy;}
        // below set just checks if it's in range [0, max_energy]
        // if out of bounds sets it to 0 or max_energy
        set{_energy = Mathf.Clamp(value, 0, _maxEnergy);}
    }

    public float energyPercentage {get {return Energy / _maxEnergy; }}

    // todo - think whether below is needed
    // ? - could do without below and have energy be in range [0, 1]
    // ? - still think it maybe better if energy can have wider range like [0, 100]
    [SerializeField]
    [Tooltip("Maximum Energy this entity can have. Cannot increase energy to be more than this!")]
    protected float _maxEnergy = 100f;

    [SerializeField]
    [Tooltip("Energy decay per second")]
    protected float _energyDecay;
    public float EnergyDecay { get {return _energyDecay; } set{_energyDecay = value;}}

    // end energy variables


    // state machine variables
    // todo - decide when below is set to true
    // ? on every call heard?
    // ? set to false in Update after StateMachine update
    protected bool _eventOccured = false;   // so that some probabilistic conditions are checked only when new events occur, not every frame
    public bool eventOccured {get {return _eventOccured; }}

    [SerializeField]
    private StateSO initialState;
    private StateMachine stateMachine;
    // end state machine variables

    // Vision variables
    [SerializeField]
    [Tooltip("How far can this entity see")]
    private float viewRadius;
    
    
    [SerializeField]
    [Tooltip("How wide (angle in radians) can this entity see. Change this depedning if it's meerkat, predator, ...\nNote that meerkats have nearly 360 degrees width of vision.")]
    protected float viewAngle = 1.5f;

    
    private Vector2 forward {get {return transform.right; }}
    // ? above is forward direction for 2D, depending on entity rotation
    
    protected List<Entity> visibleEntities;


    [SerializeField]
    [Tooltip("How long to wait (seconds) before its vision should be recalculated, ie to recalculate what it sees. ")]
    private float _defaultViewRecalc = 1f;
    protected float _viewRecalculation = 1f;
    public float ViewRecalculation {get {return _viewRecalculation;} set{_viewRecalculation = value;}}
    protected float lastViewRecalc;
    // END Vision variables

    // Info Singleton variables
    // public variable for getting info for easy communication with other entities
    [SerializeField]
    protected PredatorInfo predatorInfo = default;
    [SerializeField]
    protected MeerkatsInfo meerkatsInfo = default;
    // END Info Singleton variables



    // rotation methods
    // so states can make an entity rotate, not just instantly, 
    // but rather say rotate this way
    // and then it's gradually applied - physics based
    public void SetRotationForce(float force)
    {
        angularForce = force;
    }

    public void AddRotationImpulse(float impulse)
    {
        angularVelocity += impulse;
    }

    // facing method
    // Returns the angular force that turns the entity toward the target pos
    public float ComputeFacingForce(Vector2 target)
    {
        Vector2 dir = target - (Vector2)transform.position;
        if (dir.sqrMagnitude < 0.0001f) return 0f;

        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Shortest signed angle in [-180, 180], handles the 359 -> 0 wrap
        float error = Mathf.DeltaAngle(transform.eulerAngles.z, targetAngle);

        // Extra braking so it settles without overshooting (critical damping)
        // todo - check whether `AVDamping` below works well or another variable is needed
        float extraDamping = Mathf.Max(0f, 2f * Mathf.Sqrt(facingStiffness) - AVDamping);

        return facingStiffness * error - extraDamping * angularVelocity;
    }

    public void FaceTowards(Vector2 target)
    {
        angularForce = ComputeFacingForce(target);
    }        

    // what gets called in update
    private void UpdateRotation()
    {
        float dt = Time.deltaTime;
        angularVelocity += angularForce * dt;
        
        // decay
        angularVelocity *= Mathf.Exp(-AFDamping * dt);
        angularForce *= Mathf.Exp(-AFDamping * dt);

        // in case it's faster than max speed in either direction
        angularVelocity = Mathf.Clamp(angularVelocity, -MaxAngularVelocity, MaxAngularVelocity);

        // apply rotation
        transform.Rotate(0f, 0f, angularVelocity * dt);
    }

    // end rotation methods




    // Vision methods
    public bool CanSee(Entity entity)
    {
        // whether another entity is visible in the vision of this one
        // the vision of entity is defined as a cone
        // with radius and width of angle
        Vector2 otherPos = entity.transform.position;
        Vector2 toTarget = otherPos - (Vector2)transform.position;

        // check if target is not that far, within the enitity's vision radius
        // using squares since it's faster than computing square root
        if (toTarget.sqrMagnitude > viewRadius * viewRadius) return false;

        // check if target is within the entity's cone
        // ie it's not behind it, wrt what the entity sees
        // times 0.5f since it's half of the angle to the left and half of the angle to the right
        if (Vector2.Angle(forward, toTarget) > viewAngle * 0.5f) return false;

        // todo - add line raycasting, when you add visual blocks

        return true;
    }

    public int SetVisibleEntities(IEnumerable<Entity> entities)
    {
        // ! note that this method will be mainly used for the predator to see what meerkats it can see
        // ? and for now it will be called once every second, not every frame

        // ! meanwhile meerkats will only use above method, while working under the assumption there is only 1 predator

        // todo - optimize it so that it doesn't create a new list every time

        // from the array, list, any collection
        // add the visible ones
        visibleEntities = new List<Entity>();
        foreach(Entity e in entities)
        {
            if (CanSee(e))
            {
                visibleEntities.Add(e);
            }
        }

        return visibleEntities.Count;
    }

    protected void OnDrawGizmosSelected()
    {
        // below is for drawing the vision cone
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewRadius);


        Vector3 left = Quaternion.Euler(0, 0, viewAngle * 0.5f) * forward;
        Vector3 right = Quaternion.Euler(0, 0, -viewAngle * 0.5f) * forward;
        Gizmos.DrawRay(transform.position, left * viewRadius);
        Gizmos.DrawRay(transform.position, right * viewRadius);
    }

    public virtual void RecalculateView()
    {
        // ? this method should be overriden by inheriting classes
        // ? the method is public in case some state needs to trigger a view recalc
    }

    public void ResetViewRecalc()
    {
        _viewRecalculation = _defaultViewRecalc;
    }
    // end Vision methods


    // base monobehaviour methods 
    public virtual void Awake()
    {
        wanderHeading = Random.Range(0, 2*Mathf.PI);

        stateMachine = new StateMachine(initialState);
        stateMachine.Reset(this);
    }


    public virtual void Update() {
        
        // view recalculation
        if(Time.time - lastViewRecalc > ViewRecalculation)
        {
            RecalculateView();
            lastViewRecalc = Time.time;
        }
        
        // energy decay
        Energy -= EnergyDecay * Time.deltaTime;
        // Debug.Log($"Energy ({Energy}), EnergyDecay ({EnergyDecay})");
        
        // state machine
        stateMachine.Update(this);
        
        _eventOccured = false;

        // update rotation - calculate and apply inside the method
        UpdateRotation();

        // apply movement
        this.transform.position += (velocityVector * Time.deltaTime);
    }
    // base monobehaviour methods 

}

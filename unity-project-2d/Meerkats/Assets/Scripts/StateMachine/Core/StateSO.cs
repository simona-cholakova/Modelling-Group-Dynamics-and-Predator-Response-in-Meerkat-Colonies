using UnityEngine;

//[CreateAssetMenu(fileName = "StateSO", menuName = "Scriptable Objects/StateSO")]
// no asset menu for abstract class - will have though for each subclass
public abstract class StateSO : ScriptableObject
{
    // anything implementing needs to specify State, fields and transitions with conditions to other states


    // it can also have fields associated with it
    // example MoveStateSO
    //      - state is of type MoveState
    //      - additional fields - max_speed, acceleration, etc.
    // because those fields can have different values for different users
    // different types of enemies may move with different speeds
    // player will likely move with different speed from enemies
    // but can use this for both - same MoveState, MoveStateSO - just different parameters

    public string stateName {get; protected set;}

    // transitions to other states
    [SerializeField] private Transition[] transitions;


    [SerializeField]
    [Tooltip("How much energy decays (is decreased) per second while in this state")]
    protected float _energyDecay;
    public float EnergyDecay {get {return _energyDecay;}}

    public virtual StateSO checkTransitions(Entity entity)
    {
        for (int i = 0; i < transitions.Length; i++)
        {
            if (transitions[i].CheckConditions(entity))
            {
                return transitions[i].toState;
            }
        }
        return null;
    }


    public virtual void OnEnable()
    {
        
    }


    // passing the StateMachine using as argument to get any components if needed
    public virtual void OnEnter(Entity entity) {
        // Debug.Log($"state <{name}> - on enter");
        entity.EnergyDecay = EnergyDecay;
        onEnter(entity);
    }

    public virtual void OnUpdate(Entity entity)
    {
        onUpdate(entity);
    }

    public virtual void OnExit(Entity entity)
    {
        onExit(entity);
    }

    protected abstract void onEnter(Entity entity);
    protected abstract void onUpdate(Entity entity);
    protected abstract void onExit(Entity entity);
}

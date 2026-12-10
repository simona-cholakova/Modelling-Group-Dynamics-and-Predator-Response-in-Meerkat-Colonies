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


    protected MState _state;
    public MState state { get { return _state; } }

    // transitions to other states
    [SerializeField] private Transition[] transitions;


    [SerializeField]
    [Tooltip("How much energy decays (is decreased) per second while in this state")]
    protected float _energyDecay;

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

    // every inheriting class should override this to create the _state instance
    protected abstract void CreateState();

    // below is, so that the state object is recreated when parameters/arguments are changed
    #if UNITY_EDITOR
    public void OnValidate()
    {
        CreateState();
        // Debug.Log($"Creating state (type <{_state.name}>) again, OnValidate!");
    }
#endif

    public virtual void OnEnable()
    {
        if(_state == null)
        {
            CreateState();
        }
    }
}

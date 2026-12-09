using UnityEngine;

[CreateAssetMenu(fileName = "XCallCount", menuName = "Conditions/Meerkats/Call Count")]
public class CallCount : TCondition {
    
    [SerializeField]
    [Tooltip("Which call type to count for this condition")]
    private CT callType = CT.closeCall;

    [SerializeField]
    [Tooltip("Minimum number of calls (of selected type) needed to be heard for this condition to be true. Condition uses `>=`, not `>`")]
    private int minimumCalls = 1;

    public override bool Check(Entity entity)
    {
        if(entity is not Meerkat m) return false;

        return m.callsHeard[(int) callType] >= minimumCalls;
    }

}
using UnityEngine;

[CreateAssetMenu(fileName = "ClosestCallDistanceAtLeast", menuName = "Conditions/Meerkats/Closest Call Distance greater than")]
public class ClosestCallDistanceAtLeast : TCondition {
    

    [SerializeField]
    [Tooltip("Minimum threshold for which this condition is true. Note that this condition considers all types of calls, recently heard. Length of recently depends on the type of call.")]
    private float threshold = 10f;

    public override bool Check(Entity entity)
    {
        if(entity is not Meerkat m) return false;

        return m.closestCallDistance >= threshold;
    }

}
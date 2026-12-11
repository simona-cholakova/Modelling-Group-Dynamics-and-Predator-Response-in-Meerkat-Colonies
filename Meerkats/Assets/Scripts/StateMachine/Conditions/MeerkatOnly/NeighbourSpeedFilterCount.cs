using UnityEngine;

[CreateAssetMenu(fileName = "NeighbourSpeedFilterCount", menuName = "Conditions/Meerkats/Number of neighbours moving at speed greater than X")]
public class NeighbourSpeedFilterCount : TCondition {
    

    [SerializeField]
    [Tooltip("Minimum speed threshold for which neighbours to count. Note that this condition considers only visible neighbours moving faster than the typed speed.")]
    private float speedThreshold = 10f;
    
    [SerializeField]
    [Tooltip("Minimum number of neighbours for which this condition is true. Note that this condition considers only visible neighbours moving faster than the typed speed.")]
    private int countThreshold = 1;


    public override bool Check(Entity entity)
    {
        if(entity is not Meerkat m) return false;

        return m.neighbourCountFilter(speedThreshold) >= countThreshold;
    }

}
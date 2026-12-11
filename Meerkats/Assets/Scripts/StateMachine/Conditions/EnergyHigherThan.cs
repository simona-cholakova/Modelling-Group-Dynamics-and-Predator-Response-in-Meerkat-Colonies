using UnityEngine;

[CreateAssetMenu(fileName = "EnergyHigherThan", menuName = "Conditions/Energy higher than")]
public class EnergyHigherThan : TCondition {
    [SerializeField]
    [Tooltip("When entity has energy % >= than this value (should be between 0 and 1), condition is true")]
    private float threshold = 0.5f;

    public override bool Check(Entity entity)
    {
        return entity.energyPercentage >= threshold;
    }
}
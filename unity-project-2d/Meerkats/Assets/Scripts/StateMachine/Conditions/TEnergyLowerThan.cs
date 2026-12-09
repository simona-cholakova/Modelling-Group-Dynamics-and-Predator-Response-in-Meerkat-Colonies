using UnityEngine;

[CreateAssetMenu(fileName = "EnergyLowerThan", menuName = "Conditions/Energy lower than")]
public class EnergyLowerThan : TCondition
{
    [SerializeField]
    [Tooltip("When entity has energy % <= than this value (should be between 0 and 1), condition is true")]
    private float minEnergy = 0.5f;

    public override bool Check(Entity entity)
    {
        return entity.energyPercentage <= minEnergy;
    }
}
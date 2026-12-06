using UnityEngine;

[CreateAssetMenu(fileName = "QuorumReached", menuName = "Meerkat Conditions/Quorum Reached")]
public class QuorumReachedCondition : TCondition
{
    public override bool Check(Entity entity)
    {
        return entity is Meerkat m && m.groupDeparture;
    }
}
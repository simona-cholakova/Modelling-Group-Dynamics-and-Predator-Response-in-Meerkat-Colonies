using UnityEngine;

[CreateAssetMenu(fileName = "VotingTimeout", menuName = "Conditions/Meerkats/Voting Timeout")]
public class VotingTimeoutCondition : TCondition
{
    [SerializeField]
    [Tooltip("Seconds to wait for a quorum before giving up. ASSUMED. Keep below the call timeout (10 s for movingCall)")]
    private float timeout = 8f;

    public override bool Check(Entity entity)
    {
        return entity is Meerkat m && Time.time - m.votingStartTime >= timeout;
    }
}
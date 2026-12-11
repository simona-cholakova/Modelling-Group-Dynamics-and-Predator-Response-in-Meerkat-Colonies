using UnityEngine;

[CreateAssetMenu(fileName = "VotesReached", menuName = "Conditions/Meerkats/Votes Reached")]
public class VotesReachedCondition : TCondition
{
    [SerializeField] private CT callType = CT.movingCall;
    [SerializeField]
    [Tooltip("Minimum unique callers heard, including itself. Paper: about 3. ASSUMED as a fixed count")]
    private int requiredVotes = 3;

    public override bool Check(Entity entity)
    {
        return entity is Meerkat m && m.callsHeard[(int) callType] >= requiredVotes;
    }
}
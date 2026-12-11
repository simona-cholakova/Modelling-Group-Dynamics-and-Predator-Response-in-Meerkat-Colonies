using UnityEngine;

[CreateAssetMenu(fileName = "VotingStateSO", menuName = "Meerkat States/Voting State")]
public class M_VotingSO : StateSO
{
    [SerializeField]
    [Tooltip("Which call type this voting state is about: movingCall for leaving a patch, recruitCall for mobbing, ...")]
    private CT voteCallType = CT.movingCall;

    public override void OnEnable()
    {
        base.OnEnable();
        stateName = "Voting";
    }

    protected override void onEnter(Entity entity)
    {
        if (entity is not Meerkat m) return;
        m.votingStartTime = Time.time;
        m.SendCallNow(voteCallType, !m.tryMoveCall);   // joined = entered without lost patience
        entity.velocityVector = Vector3.zero;
    }

    protected override void onUpdate(Entity entity)
    {
        entity.velocityVector = Vector3.zero;
        // todo - maybe keep spacing forces while voting
    }

    protected override void onExit(Entity entity)
    {
        entity.velocityVector = Vector3.zero;
    }
}
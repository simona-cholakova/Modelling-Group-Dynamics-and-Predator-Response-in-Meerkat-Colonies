using UnityEngine;

public class M_Voting : MState
{
    // general voting state: send one vote call of this type, then wait for others
    // transitions out (quorum, timeout, predator) are set in the StateSO in the Inspector
    private CT voteCallType;

    public M_Voting(float energyDecay, CT voteCallType) : base(energyDecay)
    {
        this.voteCallType = voteCallType;

        this.name = "Voting";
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
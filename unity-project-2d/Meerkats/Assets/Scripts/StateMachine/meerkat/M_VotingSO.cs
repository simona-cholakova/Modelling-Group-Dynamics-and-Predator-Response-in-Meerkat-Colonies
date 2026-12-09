using UnityEngine;

[CreateAssetMenu(fileName = "VotingStateSO", menuName = "Meerkat States/Voting State")]
public class M_VotingSO : StateSO
{
    [SerializeField]
    [Tooltip("Which call type this voting state is about: movingCall for leaving a patch, recruitCall for mobbing, ...")]
    private CT voteCallType = CT.movingCall;

    private void OnEnable()
    {
        if (_state == null) _state = new M_Voting(_energyDecay, voteCallType);
    }
}
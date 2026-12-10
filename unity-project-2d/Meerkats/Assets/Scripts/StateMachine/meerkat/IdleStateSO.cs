using UnityEngine;

[CreateAssetMenu(fileName = "IdleStateSO", menuName = "Meerkat States/Idle State")]
public class IdleStateSO : StateSO
{
    protected override void CreateState()
    {
        _state = new M_Idle(_energyDecay);
    }
}
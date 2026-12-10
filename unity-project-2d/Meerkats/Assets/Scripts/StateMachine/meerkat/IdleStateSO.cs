using UnityEngine;

[CreateAssetMenu(fileName = "IdleStateSO", menuName = "Meerkat States/Idle State")]
public class IdleStateSO : StateSO
{
    private void OnEnable()
    {
        _state = new M_Idle(_energyDecay);
    }
}
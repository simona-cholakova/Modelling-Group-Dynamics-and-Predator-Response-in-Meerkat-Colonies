using UnityEngine;

[CreateAssetMenu(fileName = "RunStateSO", menuName = "Meerkat States/Run State")]
public class RunStateSO : StateSO
{
    [SerializeField] private float speed = 5f;

    protected override void CreateState()
    {
        _state = new M_Run(_energyDecay, speed);
    }
}
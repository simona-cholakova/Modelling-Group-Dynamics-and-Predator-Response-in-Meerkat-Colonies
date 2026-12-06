using UnityEngine;

[CreateAssetMenu(fileName = "SentinelStateSO", menuName = "Meerkat States/Sentinel State")]
public class SentinelStateSO : StateSO
{
    
    [SerializeField]
    [Tooltip("How long to wait to recalculate view per second. Default is every frame (1/60=0.016 seconds).")]
    private float viewRecalculation = 0.016f;
    
    [SerializeField]
    [Tooltip("Max random rotation impulse (to be added to rotation velocity) when no predator is visible. Basically when predator isn't visible, the meerkat turns around randomly to check it's blind angles. You can think of this as a maximum allowed turn in a time unit.")]
    private float maxRandomRotationImpulse = 5f;

    void OnEnable() {
        if(_state == null)
        {
            _state = new SentinelState(_energyDecay, viewRecalculation, maxRandomRotationImpulse); 
        }
    }

}
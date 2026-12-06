using UnityEngine;

[CreateAssetMenu(fileName = "MovingStateSO", menuName = "Meerkat States/Moving State")]
public class M_MovingSO : StateSO
{
    [SerializeField] [Tooltip("Moving speed relative to foraging. Measured: 7.06 / 3.31 = 2.1")]
    private float speedMultiplier = 2.1f;
    [SerializeField] private float exploringForce = 0.5f;   // keep equal to the Foraging value
    [SerializeField] private float maxTurn = 0.1f;
    [SerializeField] private float closeLimit = 2;
    [SerializeField] private float farLimit = 10;
    [SerializeField] private float repulsiveForce = 1;
    [SerializeField] private float attractiveForce = 1.5f;

    private void OnEnable()
    {
        if (_state == null)
            _state = new M_Moving(_energyDecay, speedMultiplier, exploringForce, maxTurn,
                                  repulsiveForce, attractiveForce, closeLimit, farLimit);
    }
}
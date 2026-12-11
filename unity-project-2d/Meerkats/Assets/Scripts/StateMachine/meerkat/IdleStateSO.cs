using UnityEngine;

[CreateAssetMenu(fileName = "IdleStateSO", menuName = "Meerkat States/Idle State")]
public class IdleStateSO : StateSO
{

    public override void OnEnable()
    {
        base.OnEnable();
        stateName = "idle";
    }

    protected override void onEnter(Entity entity)
    {
        entity.velocityVector = Vector3.zero;
    }

    protected override void onUpdate(Entity entity) { }

    protected override void onExit(Entity entity) { }
}
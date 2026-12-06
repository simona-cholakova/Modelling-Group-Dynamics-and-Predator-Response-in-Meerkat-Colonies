using UnityEngine;
// * Important - this is a temporary condition, it will be replaced by a more complex one that takes into account the chorus and the group departure

[CreateAssetMenu(fileName = "MovingDurationElapsed", menuName = "Meerkat Conditions/Moving Duration Elapsed")]
public class MovingDurationElapsedCondition : TCondition
{
    [SerializeField] [Tooltip("ASSUMED. The paper only shows elevated speed for at least 5 min")]
    private float duration = 30f;

    public override bool Check(Entity entity)
    {
        return entity is Meerkat m && Time.time - m.movingStartTime >= duration;
    }
}
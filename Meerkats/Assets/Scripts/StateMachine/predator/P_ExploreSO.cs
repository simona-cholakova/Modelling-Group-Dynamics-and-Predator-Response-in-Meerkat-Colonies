using UnityEngine;

[CreateAssetMenu(fileName = "ExploreStateSO", menuName = "Predator States/Explore State")]
public class P_ExploreSO : StateSO
{
    [SerializeField] 
    private float speed = 2.5f;

    [SerializeField]
    [Tooltip("How much to turn when exploring (in radians). 0.35 ~ 20 degrees. I think any more than this and it will erratically change directions.")]
    private float maxTurn = 0.35f;


    [SerializeField]
    [Tooltip("How much to wait until doing a random turn depending on Max Turn variable.")]
    private float turnCooldown = 3f;


    // todo - REMOVE BELOW
    // ! below variable makes it NOT STATELESS
    private float lastTurnTime;

    protected override void onEnter(Entity entity)
    {
        lastTurnTime = 0f;
    }

    protected override void onExit(Entity entity)
    {
        entity.velocityVector = Vector3.zero;
    }

    protected override void onUpdate(Entity entity)
    {
        if(entity is not Predator p) return;

        float now = Time.time;
        if(now - lastTurnTime > turnCooldown)
        {
            float randomAngle = Random.Range(-maxTurn, maxTurn);
            Vector3 currentDirection = new Vector3(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle), 0f);
            p.velocityVector = speed * currentDirection;
        }
        // setting velocity vector in the if block
        // since if it doesn't change direction why re-set it again


    }
}
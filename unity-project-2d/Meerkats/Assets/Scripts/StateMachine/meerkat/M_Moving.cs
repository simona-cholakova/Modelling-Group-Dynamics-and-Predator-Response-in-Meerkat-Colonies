using UnityEngine;

public class M_Moving : MState
{
    // todo - transitions out of Moving state, it doesn't react to a predator yet, it just keeps moving
    private float speedMultiplier, explore_f, maxTurn;
    private float repulse_f, attract_f, close_limit, far_limit;

    public M_Moving(float energyDecay, float speedMultiplier, float explore_f, float maxTurn,
                    float repulse_f, float attract_f, float close_limit, float far_limit) : base(energyDecay)
    {
        this.speedMultiplier = speedMultiplier;
        this.explore_f = explore_f;
        this.maxTurn = maxTurn;
        this.repulse_f = repulse_f;
        this.attract_f = attract_f;
        this.close_limit = close_limit;
        this.far_limit = far_limit;

        this.name = "Moving";
    }

    protected override void onEnter(Entity entity)
    {
        if (entity is not Meerkat m) return;
        m.movingStartTime = Time.time;
    }

    protected override void onExit(Entity entity)
    {
        entity.velocityVector = Vector3.zero;
    }

    protected override void onUpdate(Entity entity)
    {
        if (entity is not Meerkat m) return;

        Vector3 current = m.transform.position;
        Vector3 output_force = Vector3.zero;

        // spacing from close calls (same as foraging)
        foreach (var (_, call) in m.recentCallers.Values)
        {
            Vector3 diff = current - call.pos;
            float distance = new Vector2(diff.x, diff.y).magnitude;
            if (distance < close_limit)
                output_force += repulse_f * diff.normalized;
            else if (distance > far_limit)
                output_force -= attract_f * diff.normalized;
        }

        // shared group heading plus a small wobble
        Vector2 h = m.departureHeading;
        float baseAngle = Mathf.Atan2(h.y, h.x);
        float angle = baseAngle + Random.Range(-maxTurn, maxTurn);
        output_force += explore_f * speedMultiplier * new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);

        output_force.z = 0;
        m.velocityVector = output_force;
    }
}
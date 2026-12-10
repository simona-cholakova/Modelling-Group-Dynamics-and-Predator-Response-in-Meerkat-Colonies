using UnityEngine;

[CreateAssetMenu(fileName = "ProbabilisticCallCount", menuName = "Conditions/Meerkats/Probabilistic Call Count")]
public class ProbabilisticCallCount : TCondition {
    
    [SerializeField]
    [Tooltip("Which call type to count for this condition")]
    private CT callType = CT.closeCall;

    [SerializeField]
    [Tooltip("Used in sigmoid formula: random < 1 / (1 + e ^ [beta*(T - callCount)]). Default values are from the logistic regression fitted to Bousquets et. al. research observations.")]
    private float T = 2.57f;

    [SerializeField]
    [Tooltip("Used in sigmoid formula: random < 1 / (1 + e ^ [beta*(T - callCount)]). Default values are from the logistic regression fitted to Bousquets et. al. research observations.")]
    private float beta = 1.03f;

    [SerializeField]
    [Tooltip("ASSUMED: how many meerkats a meerkat thinks are in the group (paper: 6 to 19). Used to scale the first roll")]
    private int estimatedGroupSize = 10;

    [SerializeField]
    [Tooltip("ON: first-wave rolls are scaled so the whole group enters with the paper's probability. OFF: original behaviour, every meerkat rolls the plain sigmoid")]
    private bool calibrateToGroupLevel = true;

    public override bool Check(Entity entity)
    {
        if(entity is not Meerkat m) return false;
        if(!m.eventOccured) return false;
        // 2nd false is so that it doesn't randomly try every frame
        // that will trigget the condition almost every second even if threshold is low
        // like if it ties 60 times (60fps), it's not unlikely that it will be false even if probability is 0.05

        int callCnt = m.callsHeard[(int) callType];
        if (callCnt <= 0) return false;

        float threshold = 1 / (1 + Mathf.Exp(beta * (T - callCnt)));   // his original: plain sigmoid

        // first wave: nobody has joined by a roll yet -> scale so that P(at least one passes) = threshold
        // cascade: someone already joined -> keep the plain sigmoid so followers can build up
        if (calibrateToGroupLevel && m.JoinedCallers(callType) == 0)
        {
            int rollers = Mathf.Max(1, estimatedGroupSize - callCnt);   // callers don't roll
            threshold = 1f - Mathf.Pow(1f - threshold, 1f / rollers);
        }
        return Random.value < threshold;
    }

}
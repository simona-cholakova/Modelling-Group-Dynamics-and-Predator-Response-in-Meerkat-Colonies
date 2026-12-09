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

    public override bool Check(Entity entity)
    {
        if(entity is not Meerkat m) return false;
        if(!m.eventOccured) return false;
        // 2nd false is so that it doesn't randomly try every frame
        // that will trigget the condition almost every second even if threshold is low
        // like if it ties 60 times (60fps), it's not unlikely that it will be false even if probability is 0.05
        

        int callCnt = m.callsHeard[(int) callType];
        float threshold = 1 / (1 + Mathf.Exp(beta * (T - callCnt)));
        return Random.value < threshold;
    }

}
using UnityEngine;

public class Call
{
    readonly public static int numberOfCallTypes = System.Enum.GetValues(typeof(CT)).Length;
    readonly public CT type;
    readonly public Vector3 pos;
    readonly public Vector3 direction;
    readonly public int callerId;
    readonly public bool joined;   // true if this vote came from passing a roll, false if from lost patience


    public Call(CT type, Vector3 pos, Vector3 direction, int callerId, bool joined)
    {
        this.type = type;
        this.pos = pos;
        this.direction = direction;
        this.callerId = callerId;
        this.joined = joined;
    }

    // kinda makes sense to put it here
    public static float Timeout(CT type)
    {
        // how long a call should last depending on its type
        // todo - add for other call types, specific values
        switch (type)
        {
            case CT.closeCall:
                return 2f;
            case CT.movingCall:
                return 10f;
            case CT.foragingCall:
                return 10f;
            default:
                Debug.Log($"Timeout for calls of {type} is not defined. Going to default of 10 seconds");
                return 10f;
        }
    }
}

public enum CT
{
    closeCall,
    movingCall,
    foragingCall,
    runCall,
    recruitCall,
    recruitMobCall,
    // sentinel calls below
    alarm,
    longSentinel,
    shortSentinel
}
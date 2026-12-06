using UnityEngine;

public class Call
{
    readonly public static int numberOfCalls = 6;
    readonly public CT type;
    readonly public Vector3 pos;
    readonly public Vector3 direction;
    readonly public int callerId;

    public Call(CT type, Vector3 pos, Vector3 direction, int callerId)
    {
        this.type = type;
        this.pos = pos;
        this.direction = direction;
        this.callerId = callerId;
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
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;


public class Meerkat : Entity
{

    // EVENT variables


    // CHORUS EVENT
    [SerializeField]
    [Tooltip("How long to wait before concluding all the callse heard in the curent chorus. To evaluate some conditions once per chorus start")]
    private float chorusTimeout = 1f;

    private float[] _chorusUpdate;
    // _chorusStarted[i] - the last time a chorus update of this type of calls
    // for now just using it for movingCall for foraging -> moving transition
    // reset to -1 when chorus ends

    // to not do a for loop every frame
    // save a bit on time
    private bool activeChorus;
    // END CHORUS EVENT

    // todo - split call variables below into different categories
    // todo - cause right now it's almost everything is call related

    // end EVENT variables

    // CALL variables
    [SerializeField]
    private CallManager callManager;

    // used for knowing when to 'forget' a call
    // key is caller id
    // time - the time the caller gave a call
    // type - type of the call given by caller
    private Dictionary<int, (float time, Call call)> _recentCallers;
    public IReadOnlyDictionary<int, (float time, Call call)> recentCallers {get {return _recentCallers; }}

    // using a dictionary for above, since I think it's kinda wasteful to use an array which might have lots of empty values most of the time
    // also if meerkats die/spawn, there might be some spots in the array which will remain null for a while
    // even if pooling is used, the 1st argument still holds that it will be empty most of the time

    private int[] _callsHeard;
    public IReadOnlyList<int> callsHeard {get {return _callsHeard; }}
    
    
    public Vector2 departureHeading => callManager.DepartureHeading;

    [SerializeField]
    [Tooltip("For how long (seconds) to wait until giving a call")]
    private float callCooldown = 10;      // for how long (seconds) to memorize certain calls
    // todo - above is def not a fixed value
    // todo - how to handle above if it's not a fixed cooldown
    
    private static int _nextId = 0;
    public int callerId { get; private set; }

    private float _lastCallTime = 0f;

    // END CALL variables


    // Food variables
    [SerializeField]
    [Tooltip("When digging for food, how big is the area that is checked for food")]
    private float digRadius = 1f;
    [SerializeField]
    [Tooltip("Patience when foraging, how many unsuccessfull attempts until it gives a move call, to get the group to move to another spot. Should be at least 1.")]
    private int _foragingPatience;
    // todo - maybe model above with a float and some function?

    private float _failedDigs;
    public float failedDigs {get {return _failedDigs;} set {_failedDigs = value; }}
    // * public version should be used by foraging state


    private float _lastDigTime;
    public float timeSinceLastDig {get {return Time.time - _lastDigTime; }}

    public bool tryMoveCall {get {return _failedDigs >= _foragingPatience; }}
    // END Food variables
    
    // Predator variables
    private Vector3 _threatPosition;
    public Vector3 threatPosition {get {return _threatPosition; }}   // where the predator is
    
    // below is set to true when predator is seen
    private bool _inDanger;
    public bool inDanger {get {return _inDanger;}}


    // last time predator was seen
    private float _predatorSeen;
    public float PredatorSeen {get {return _predatorSeen; }}
    // todo - set like a stress variable, like for how long to run from predator's last seen position, even after predator is not visible
    // END Predator variables


    private readonly int foodLayer = 8;

    public void receiveCall(Call call)
    {
        if(_recentCallers.TryGetValue(call.callerId, out var stored))
        {
            if(stored.call.type != call.type)
            {
                _callsHeard[(int) stored.call.type]--;
                _callsHeard[(int) call.type]++;
            }
        }
        _recentCallers[call.callerId] = (Time.time, call);

    }

    private void Awake() {
        callerId = _nextId++;
    }
    private void Start() {
        callManager.addMeerkat(this);
        _callsHeard = new int[Call.numberOfCallTypes];
    }

    public int getNumberOfCallsHeard(CT type)
    {
        // ! NOTE - CURRENTLY THE NUMBER OF CLOSE CALLS HEARD IS NOT STORED
        // ? SINCE IT'S CURRENLTY USED TO CALCULATE AN AVG POSITION
        // get number of calls a meerkat has heard recently of a specific call type 
        return _callsHeard[(int) type];
    }


    // CALL PROCESSING METHODS    

    private void ForgetCalls()
    {
        float now = Time.time;
        
        // list of ids to remove, ie calls to 'forget'
        var toRemove = new List<int>();
        foreach(var (callerId, (time, call)) in _recentCallers)
        {
            if(now - time >= Call.Timeout(call.type))
            {
                toRemove.Add(callerId);
                _callsHeard[(int) call.type]--;
            }
        }
        // remove the calls over timeout
        foreach(var id in toRemove)
        {
            _recentCallers.Remove(id);
        }
    }

    public bool MakeCall(Call call)
    {
        // ? this method is so that the states can make a call
        float now = Time.time;
        if(now - _lastCallTime < callCooldown) return false;

        callManager.sendCall(call);
        _lastCallTime = now;

        return true;
    }
    // END CALL PROCESSING METHODS

     // Food methods
    public void Dig()
    {
        // * - cast a collider at current spot
        Collider2D hit = Physics2D.OverlapCircle(transform.position, digRadius, foodLayer);

        // * - if any food is hit, consume it
        if(hit != null)
        {
            // ? not checking if below is null, since above collision is cast on foodLayer only
            Food food = hit.GetComponent<Food>();
            food.Consume();
            _failedDigs = 0;

            // todo - energy gained and stuff - 2nd progress report
        }else _failedDigs++;

        _lastDigTime = Time.time;

    }
    // END Food methods
    // Vision methods
    public override void RecalculateView()
    {
        base.RecalculateView();
        _inDanger = CanSee(predatorInfo.predator);

        if (_inDanger){
            _threatPosition = predatorInfo.position;
            _predatorSeen = Time.time;
        }else{
            _threatPosition = Vector3.zero;
        }
    }

    // END Vision methods


    // Chorus event methods
    // to fire an event once per chorus
    private void CheckActiveChorus()
    {
        if(!activeChorus) return;

        bool active=false;
        // do a for loop through 
        for(int i=0; i<_chorusUpdate.Length; i++)
        {
            if(_chorusUpdate[i] != -1)
            {
                active = true;
                if(Time.time - _chorusUpdate[i] >= chorusTimeout)
                {
                    _chorusUpdate[i] = -1;
                    _eventOccured = true;
                }
            }
        }
        if (!active)
        {
            activeChorus = false;
        }
    }

    private void UpdateChorusType(CT callType)
    {
        // called once per every new call
        int i = (int) callType;
        _chorusUpdate[i] = Time.time;
    }
    // end Chorus event method

    void OnEnable()
    {
        meerkatsInfo.Add(this);
    }
    void OnDisable()
    {
        meerkatsInfo.Remove(this);
    }

    protected override void Update()
    {
        processCalls();

        base.Update();

        //  - forget calls heard over time
        ForgetCalls();
        // todo - how to implement above regarding close calls

        CheckActiveChorus();
    }
}
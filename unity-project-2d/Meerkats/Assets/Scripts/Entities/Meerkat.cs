using System.Collections.Generic;
using System.Linq;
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
    
    public float closestCallDistance {get
        {
            float res = float.PositiveInfinity;
            Vector2 pos = this.transform.position;
            foreach(var (_, call) in recentCallers.Values)
            {
                float dist = (pos - (Vector2)call.pos).sqrMagnitude;
                if(dist < res * res)
                {
                    res = dist;
                }
            }
            return Mathf.Sqrt(res);
        }
    }


    
    public Vector2 departureHeading { get; set; } = Vector2.right;
    public float movingStartTime { get; set; }
    public float votingStartTime { get; set; }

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

    // Vision variables
    private Dictionary<int, Meerkat> visibleMeerkats;
    // todo - think if maybe using some interface for above is better instead of exposing whole Meerkat class

    // END Vision variables

    private static int foodLayer;

    public void receiveCall(Call call)
    {
        bool isNew = !_recentCallers.TryGetValue(call.callerId, out var stored);
        bool typeChanged = !isNew && stored.call.type != call.type;

        if (isNew) _callsHeard[(int) call.type]++;
        else if (typeChanged)
        {
            _callsHeard[(int) stored.call.type]--;
            _callsHeard[(int) call.type]++;
        }
        _recentCallers[call.callerId] = (Time.time, call);

        //a new unique caller (re)starts the chorus timer; repeat calls from the same caller don't
        if ((isNew || typeChanged) && call.type != CT.closeCall) UpdateChorusType(call.type);
    }

    protected override void Awake() {
        base.Awake();
        callerId = _nextId++;
        _recentCallers = new Dictionary<int, (float time, Call call)>();
        _callsHeard = new int[Call.numberOfCallTypes];
        _chorusUpdate = new float[Call.numberOfCallTypes];
        for (int i = 0; i < _chorusUpdate.Length; i++) _chorusUpdate[i] = -1f;

        visibleMeerkats = new Dictionary<int, Meerkat>();

        foodLayer = LayerMask.NameToLayer("Food");
    }
    private void Start() {
        callManager.addMeerkat(this);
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

    // VOTING methods
    // like MakeCall, but ignores callCooldown, so a vote is always sent
    public void SendCallNow(CT type, bool joined = false)
    {
        departureHeading = PickHeading(type);
        callManager.sendCall(new Call(type, transform.position, departureHeading, callerId, joined));
        _lastCallTime = Time.time;
    }

    // how many of the unique callers of this type that I heard came from passing a roll (not lost patience)
    public int JoinedCallers(CT type)
    {
        int cnt = 0;
        foreach (var (time, call) in _recentCallers.Values)
            if (call.type == type && call.joined) cnt++;
        return cnt;
    }

    // copy the heading of the earliest other voter, else pick a random one (ASSUMED)
    private Vector2 PickHeading(CT type)
    {
        float oldest = float.MaxValue;
        Vector2 h = Vector2.zero;
        foreach (var kv in _recentCallers)
        {
            if (kv.Key == callerId) continue;
            var (time, call) = kv.Value;
            if (call.type == type && call.direction.sqrMagnitude > 0.01f && time < oldest)
            {
                oldest = time;
                h = call.direction;
            }
        }
        if (h == Vector2.zero)
        {
            float a = Random.Range(0f, 2f * Mathf.PI);
            h = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        }
        return h.normalized;
    }

    // get the number of visible neighbours moving faster than `speed`
    public int neighbourCountFilter(float speed)
    {
        int cnt = 0;
        float sqrSpeed = speed * speed;
        foreach(var m in visibleMeerkats.Values)
        {
            if(m.velocityVector.sqrMagnitude > sqrSpeed)
            {
                cnt++;
            }
        }

        return cnt;
    }

    // END VOTING methods
    // END CALL PROCESSING METHODS

     // Food methods
    public void Dig()
    {
        // * - cast a collider at current spot
        Collider2D hit = Physics2D.OverlapCircle(transform.position, digRadius, 1 << foodLayer);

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
        
        MeerkatsViewCheck();
        PredatorViewCheck();
    }

    private void MeerkatsViewCheck()
    {
        // empty the dictionary before re-setting it
        // todo - maybe it can be optimized
        visibleMeerkats.Clear();

        // saves the observable speed of each visible neighbour
        foreach(var m in meerkatsInfo.meerkats)
        {
            if(m == this) continue;
            if (CanSee(m))
            {
                visibleMeerkats[m.callerId] = m;
            }
        }
    }

    private void PredatorViewCheck()
    {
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
        activeChorus = true;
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

        base.Update();

        //  - forget calls heard over time
        ForgetCalls();
        // todo - how to implement above regarding close calls

        CheckActiveChorus();
    }
}
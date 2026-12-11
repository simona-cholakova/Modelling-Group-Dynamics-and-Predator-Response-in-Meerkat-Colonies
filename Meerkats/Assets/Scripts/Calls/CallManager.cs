using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CallManager", menuName = "ScriptableObjects/Meerkat Call Manager")]
public class CallManager : ScriptableObject {
    // class for managing call comunication between meerkats
    //  - when meerkats send out calls
    //  - when meerkats receive calls
    //  - when meerkats decide to leave the foraging area based on quorum of moving calls
    
    [SerializeField]
    private int _maxQueueSize=30;
    public int MaxQueueSize {get {return _maxQueueSize;}} 

    // ---- moving call quorum (Bousquet et al. 2011, equation 2.1, figure 3) ----
    [Header("Moving-call quorum")]
    [SerializeField] private float quorumT = 2.57f;      // callers at which P = 0.5 (measured)
    [SerializeField] private float quorumBeta = 1.03f;   // steepness (measured)
    [SerializeField] [Tooltip("Seconds a chorus stays open. ASSUMED, paper's playback bout was 8 s")]
    private float chorusWindow = 8f;
    [SerializeField] [Tooltip("Seconds after a chorus closes before a new one can open. ASSUMED, paper's events were >= 30 min apart")]
    // todo - scale to our simulation time (1 sim second = 1 real minute) so that the cooldown is 30 sim seconds MAYBE
    private float chorusCooldown = 60f;
    [SerializeField] [Tooltip("How long the 'leave now' flag stays true so every foraging meerkat sees it")]
    private float departureFlagDuration = 1f; //how long the "group leaves" answer stays true
public Vector2 DepartureHeading { get; private set; } = Vector2.right;

    private readonly HashSet<int> chorusCallers = new HashSet<int>();
    //chorusCallers: set of meerkat IDs who have called during the current chorus, useful to avoid counting twice the same caller
    private bool chorusOpen; // is true while a chorus is collecting callers
    private float chorusStart, cooldownUntil, departureUntil;
    // when the chorus began; when the chorus cooldown ends; when the departure flag ends
    private int chorusId; //is a counter that goes up for each new chorus, meerkats use it to avoid joining the same chorus twice
    public bool ChorusOpen => chorusOpen;
    public int ChorusId => chorusId;
    // ---------------------------------------------------------------------

    private List<Meerkat> meerkats = new List<Meerkat>();   // list of all the meerkats

    private void OnEnable() {
        //ScriptableObject state survives between Play sessions in the editor, so reset it
        meerkats.Clear();
        chorusCallers.Clear();
        chorusOpen = false;
        chorusId = 0;
        chorusStart = 0f;
        cooldownUntil = 0f;
        departureUntil = 0f;
        DepartureHeading = Vector2.right;
    }
    
    public void sendCall(Call call)
    {
        //if (call.type == CT.movingCall) RegisterMovingCall(call.callerId); // if the call is a moving call, also register it for the chorus

        foreach (Meerkat meerkat in meerkats)
        {
            // todo - limit call to meerkats who are close enough
            // todo - meerkat receives call when sound propagates to it, not instantly when the call is given
            meerkat.receiveCall(call);
        }
    }

    public void addMeerkat(Meerkat meerkat)
    {
        meerkats.Add(meerkat);
    }

    // ---- quorum logic ----
    private void RegisterMovingCall(int callerId)
    //the first moving call opens the chorus, and the calls that arrive during the next 8 seconds are counted
    {
        UpdateChorus(); //in case an old chorus has timed out
        if (!chorusOpen) //if we are still in cooldown, the call is ignored. If not, it opens a new chorus, saves the start time, bumps chorusId and clears the callers
        {
            if (Time.time < cooldownUntil) return;   // calls during cooldown are ignored
            chorusOpen = true;
            chorusStart = Time.time;
            chorusId++;
            chorusCallers.Clear();
        }
        chorusCallers.Add(callerId);   // a set, so repeated calls by one meerkat count once
    }


    // closes the chorus and rolls ONCE for the whole group; safe to call every frame
    private void UpdateChorus()
    {
        if (!chorusOpen || Time.time - chorusStart < chorusWindow) return;

        chorusOpen = false;
        int n = chorusCallers.Count;
        float p = QuorumProbability(n);
        bool leave = Random.value < p;
        Debug.Log($"Chorus {chorusId}: {n} callers, P={p:F2}, group leaves = {leave}");
        if (leave)
            {
                departureUntil = Time.time + departureFlagDuration;
                float a = Random.Range(0f, 2f * Mathf.PI);
                DepartureHeading = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            }
        cooldownUntil = Time.time + chorusCooldown;
        chorusCallers.Clear();
    }

    // read by QuorumReachedCondition through Meerkat.groupDeparture
    public bool DepartureTriggered()
    {
        UpdateChorus();
        return Time.time < departureUntil;
    }

    public float QuorumProbability(int callers)
    {
        if (callers <= 0) return 0f;
        return 1f / (1f + Mathf.Exp(-quorumBeta * (callers - quorumT)));
    }

    [ContextMenu("Print quorum table")]
    private void PrintQuorumTable()
    {
        for (int n = 0; n <= 6; n++) Debug.Log($"n={n}  P={QuorumProbability(n):F2}");
    }

    private void Awake() {
    }

}
using UnityEngine;

public abstract class MState
{
    public string name = "State class";
    private float _energyDecay;
    public float EnergyDecay {get {return _energyDecay;}}


    public MState()
    {
        // default constructor
        this._energyDecay = 0f;
    }
    
    public MState(float energyDecay)
    {
        this._energyDecay = energyDecay;
    }

    // passing the StateMachine using as argument to get any components if needed
    public virtual void OnEnter(Entity entity) {
        // Debug.Log($"state <{name}> - on enter");
        entity.EnergyDecay = EnergyDecay;
        onEnter(entity);
    }

    public virtual void OnUpdate(Entity entity)
    {
        onUpdate(entity);
    }

    public virtual void OnExit(Entity entity)
    {
        onExit(entity);
    }

    protected abstract void onEnter(Entity entity);
    protected abstract void onUpdate(Entity entity);
    protected abstract void onExit(Entity entity);

}

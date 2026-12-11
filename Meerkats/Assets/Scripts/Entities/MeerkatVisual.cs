using System;
using System.Reflection;
using UnityEngine;

public class MeerkatVisual : MonoBehaviour
{
    [Serializable]
    public struct StateColor
    {
        public StateSO state;
        public Color color;
    }

    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private StateColor[] colors;
    [SerializeField] private Color defaultColor = Color.white;

    private Entity entity;
    private PropertyInfo stateProperty;
    private FieldInfo stateField;

    private void Awake()
    {
        entity = GetComponent<Entity>();
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        string[] stateNames = { "CurrentState", "State", "currentState", "state", "currentStateSO", "stateSO" };
        foreach (string stateName in stateNames)
        {
            stateProperty = entity.GetType().GetProperty(stateName, flags);
            if (stateProperty != null && typeof(StateSO).IsAssignableFrom(stateProperty.PropertyType)) break;
            stateProperty = null;

            stateField = entity.GetType().GetField(stateName, flags);
            if (stateField != null && typeof(StateSO).IsAssignableFrom(stateField.FieldType)) break;
            stateField = null;
        }
    }

    private void Update()
    {
        StateSO s = stateProperty != null
            ? stateProperty.GetValue(entity) as StateSO
            : stateField != null ? stateField.GetValue(entity) as StateSO : null;
        Color c = defaultColor;
        foreach (StateColor sc in colors)
            if (sc.state == s) { c = sc.color; break; }
        sprite.color = c;
    }
}
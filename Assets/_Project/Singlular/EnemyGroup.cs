using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemyGroup : MonoBehaviour
{
    [SerializeField] private UnityEvent AllRemovedEvent;
    private List<Groupable> group = new List<Groupable>();
    public void Add(Groupable singular)
    {
        group.Add(singular);
        singular.Subscribe(OnRemovedFromGroup);
    }

    public void OnRemovedFromGroup(Groupable singular)
    {
        group.Remove(singular);
        if (group.Count == 0)
        {
            OnLastRemoval();
        }
    }

    private void OnLastRemoval()
    {
        AllRemovedEvent?.Invoke();
    }
    
}

public interface Groupable
{
    public void Subscribe(Action<Groupable> onRemovedCallback);
}
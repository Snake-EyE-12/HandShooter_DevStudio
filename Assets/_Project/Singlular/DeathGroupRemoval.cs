using System;
using UnityEngine;

public class DeathGroupRemoval : MonoBehaviour, Groupable
{
    [SerializeField] private EnemyGroup group;

    private void Awake()
    {
        group.Add(this);
    }

    private void OnDestroy()
    {
        RemovalCallback?.Invoke(this);
    }

    private Action<Groupable> RemovalCallback;
    public void Subscribe(Action<Groupable> onRemovedCallback)
    {
        RemovalCallback += onRemovedCallback;
    }
}
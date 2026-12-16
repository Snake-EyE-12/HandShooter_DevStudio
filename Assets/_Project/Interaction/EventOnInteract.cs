using UnityEngine;
using UnityEngine.Events;

public class EventOnInteract : FirstInteractable
{
    [SerializeField] private UnityEvent _event;
    public override void OnEnterInteractable()
    {
        
    }

    protected override void Interact(Interaction interaction)
    {
        _event?.Invoke();
    }

    public override void OnExitInteractable()
    {
        
    }
}
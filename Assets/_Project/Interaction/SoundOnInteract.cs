using UnityEngine;

public class SoundOnInteract : FirstInteractable
{
    [SerializeField] private AudioSource _audioSource;
    
    public override void OnEnterInteractable()
    {
        
    }

    protected override void Interact(Interaction interaction)
    {
        _audioSource.Play();
    }

    public override void OnExitInteractable()
    {
        
    }
}
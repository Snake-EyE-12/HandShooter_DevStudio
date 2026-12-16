using UnityEngine;

public class RotateOnInteract : MonoBehaviour, Interactable
{
    private bool touched = false;
    private bool isRotating = false;

    [SerializeField] private Quaternion finalRot;
    [SerializeField] private GameObject target;
    [SerializeField] private float duration = 1f;

    private Quaternion startRot;
    private float elapsed;

    public bool IsInteractable => !touched;

    public void OnEnterInteractable()
    {

    }

    public void OnInteract(Interaction interaction)
    {
        touched = true;
        startRot = target.transform.rotation;
        elapsed = 0f;
        isRotating = true;
    }

    public void OnExitInteractable()
    {

    }

    private void Update()
    {
        if (!isRotating) return;

        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);

        target.transform.localRotation = Quaternion.Slerp(startRot, finalRot, t);

        if (t >= 1f)
        {
            target.transform.localRotation = finalRot;
            isRotating = false;
        }
    }
}

public abstract class FirstInteractable : MonoBehaviour, Interactable
{
    private bool interacted_with = false;
    public bool IsInteractable => !interacted_with;
    public abstract void OnEnterInteractable();

    public void OnInteract(Interaction interaction)
    {
        interacted_with = true;
        Interact(interaction);
    }
    protected abstract void Interact(Interaction interaction);

    public abstract void OnExitInteractable();

}
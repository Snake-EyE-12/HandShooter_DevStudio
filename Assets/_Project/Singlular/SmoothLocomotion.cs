using UnityEngine;

public class MoveToDestination : MonoBehaviour
{
    [SerializeField] private Transform destination;
    [SerializeField] private float duration = 1f;

    private Vector3 startPos;
    private float elapsed;
    private bool isMoving;
    [SerializeField] private AudioSource audioSource;

    public void StartMoving()
    {
        startPos = transform.position;
        elapsed = 0f;
        isMoving = true;
        if(audioSource) audioSource.Play();
    }

    private void Update()
    {
        if (!isMoving) return;

        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);

        transform.position = Vector3.Lerp(startPos, destination.position, t);

        if (t >= 1f)
        {
            transform.position = destination.position;
            isMoving = false;
        }
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinBox : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Winner winner)) Win();
    }

    private void Win()
    {
        audioSource.Play();
        Invoke(nameof(ResetScene), 1.5f);
    }

    private void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

public interface Winner
{
    
}
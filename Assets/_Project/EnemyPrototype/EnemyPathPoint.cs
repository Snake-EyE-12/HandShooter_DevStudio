using UnityEngine;

public class EnemyPath : MonoBehaviour
{
    [SerializeField] private EnemyPath[] connections;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.rebeccaPurple;
        Gizmos.DrawSphere(transform.position, .5f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        foreach (var connection in connections)
        {
            Gizmos.DrawLine(transform.position, connection.transform.position);
        }
    }
}

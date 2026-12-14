using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    private FullPlayerController player;

    [SerializeField] protected int health;
    [SerializeField] protected float speed = 1.0f;
    [SerializeField] protected float detectRange = 10.0f;
    [SerializeField] protected float genericStateTimer;
    [SerializeField] protected Vector3 home;
    [SerializeField] protected Vector3 pathingDestination;
    [SerializeField] protected EnemyPathfinding pathways;

    protected enum EnemyState
    {
        IDLE = 0,
        WANDER = 1,
        CHASE = 2,
        FIND = 3,
        ATTTACK = 4
    }

    [SerializeField] protected EnemyState myState;
    [SerializeField] protected EnemyState nextState;

    void Start()
    {
        player = FindAnyObjectByType<FullPlayerController>();
        myState = EnemyState.IDLE;
        genericStateTimer = 1.0f;
        nextState = EnemyState.WANDER;
        home = transform.position;
        pathingDestination = home;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
    }

    protected void ChangeState(EnemyState state, float idleTime = 0.0f)
    {
        if (idleTime == 0.0f)
        {
            myState = state;
        }
        else
        {
            nextState = state;
            myState = EnemyState.IDLE;
            genericStateTimer = idleTime;
        }
    }

    void Update()
    {
        if (health <= 0)
        {
            Die();
        }

        switch (myState)
        {
            case EnemyState.IDLE:
                IdleState();
                break;
            case EnemyState.WANDER:
                WanderState();
                break;
            case EnemyState.CHASE:
                ChaseState();
                break;
            case EnemyState.FIND:
                FindState();
                break;
            case EnemyState.ATTTACK:
                AttackState();
                break;
        }

        if (genericStateTimer > 0.0f)
        {
            genericStateTimer -= Time.deltaTime;
            if (genericStateTimer < 0.0f)
            {
                myState = nextState;
            }
        }
    }

    protected virtual void DetectPlayer()
    {
        if (Vector3.Distance(transform.position, player.transform.position) < detectRange)
        {

        }
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }

    protected virtual void IdleState()
    {
        if (genericStateTimer < 0.0f)
        {
            nextState = EnemyState.WANDER;
            genericStateTimer = Random.Range(1.0f, 2.0f);
        }
    }

    protected virtual void WanderState()
    {
        if (genericStateTimer < 0.0f)
        {
            nextState = EnemyState.IDLE;
            pathingDestination = home + new Vector3(Random.Range(-1.0f, 1.0f), 0.0f, Random.Range(-1.0f, 1.0f));
            genericStateTimer = 1.0f;
        }
        transform.position = Vector3.MoveTowards(transform.position, pathingDestination, speed * Time.deltaTime);
        transform.LookAt(pathingDestination,Vector3.up);
        if (Vector3.Distance(transform.position, pathingDestination) > 0.1f)
        {
            genericStateTimer = 1.0f;
        }
    }

    protected virtual void ChaseState()
    {

    }

    protected virtual void FindState()
    {

    }

    protected virtual void AttackState()
    {

    }

    private void OnDrawGizmosSelected()
    {
        if (myState == EnemyState.CHASE)
        {
            Gizmos.color = Color.red;
        }
        else
        {
            Gizmos.color = Color.blue;
        }

        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}

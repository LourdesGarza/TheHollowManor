using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Ghost AI for the backyard stealth section.
///   PATROL: wanders to random spots (or random patrol points) around where it was placed.
///   CHASE:  when the player comes within Detection Radius, it heads straight for them.
///           When the player gets beyond Lose Radius, it gives up and goes back to patrolling.
///   CATCH:  if it gets within Catch Distance, the player respawns at the backyard door.
///
/// Works two ways:
///   - With a NavMeshAgent on the ghost: walks around obstacles using the baked NavMesh.
///   - Without one: floats in a straight line and passes through things (very ghost-like, no NavMesh needed).
/// </summary>
[DisallowMultipleComponent]
public class GhostPatrolChase : MonoBehaviour
{
    private enum GhostState { Patrol, Chase }

    [Header("Patrol")]
    [Tooltip("How far from its starting spot the ghost wanders.")]
    [SerializeField] private float patrolRadius = 12f;

    [Tooltip("Optional: if you add points here, the ghost wanders between these (in random order) " +
             "instead of random spots inside the patrol radius.")]
    [SerializeField] private Transform[] patrolPoints;

    [SerializeField] private float patrolSpeed = 1.5f;

    [Tooltip("Pause at each patrol spot for a random time between X and Y seconds.")]
    [SerializeField] private Vector2 waitAtPointRange = new Vector2(1f, 3f);

    [Header("Chase")]
    [Tooltip("Player closer than this (metres) -> the ghost starts chasing.")]
    [SerializeField] private float detectionRadius = 6f;

    [Tooltip("Player farther than this -> the ghost stops chasing. A little bigger than Detection Radius " +
             "stops it flickering on/off at the edge. Set it equal to Detection Radius for an exact cut-off.")]
    [SerializeField] private float loseRadius = 7f;

    [SerializeField] private float chaseSpeed = 2.5f;

    [Tooltip("Player closer than this -> caught.")]
    [SerializeField] private float catchDistance = 0.9f;

    [Tooltip("After the player respawns, the ghost ignores them for this many seconds.")]
    [SerializeField] private float graceAfterRespawn = 3f;

    [Tooltip("Send the ghost back to where it started when the player respawns.")]
    [SerializeField] private bool returnToStartOnRespawn = true;

    [Header("Free-float movement (only used when there's no NavMeshAgent)")]
    [SerializeField] private float turnSpeed = 240f;

    [Header("Optional feedback")]
    [Tooltip("Optional: Animator on the ghost model.")]
    [SerializeField] private Animator animator;

    [Tooltip("Optional: name of a Bool parameter in that Animator, set true while chasing. Leave empty to skip.")]
    [SerializeField] private string chasingBoolParameter = "";

    [Tooltip("Optional: looping sound (wail / whispers) that plays only while the ghost is chasing.")]
    [SerializeField] private AudioSource chaseAudio;

    private BackyardMission mission;
    private NavMeshAgent agent;
    private GhostState state = GhostState.Patrol;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 patrolTarget;
    private int lastPatrolPointIndex = -1;
    private float waitTimer;
    private float repathTimer;
    private float ignorePlayerUntil;
    private bool hasChasingParam;

    private bool UsingAgent => agent != null && agent.enabled && agent.isOnNavMesh;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        startPosition = transform.position;
        startRotation = transform.rotation;

        if (animator != null && !string.IsNullOrEmpty(chasingBoolParameter))
        {
            foreach (AnimatorControllerParameter p in animator.parameters)
            {
                if (p.name == chasingBoolParameter && p.type == AnimatorControllerParameterType.Bool)
                {
                    hasChasingParam = true;
                    break;
                }
            }
            if (!hasChasingParam)
            {
                Debug.LogWarning($"Ghost: Animator has no Bool parameter called '{chasingBoolParameter}'.", this);
            }
        }
    }

    private void OnEnable()
    {
        BackyardMission.PlayerRespawned += HandlePlayerRespawned;
    }

    private void OnDisable()
    {
        BackyardMission.PlayerRespawned -= HandlePlayerRespawned;
    }

    private void Start()
    {
        mission = BackyardMission.Instance;
        if (mission == null)
        {
            Debug.LogError("Ghost: no BackyardMission found in the scene. Add one (see setup notes).", this);
            enabled = false;
            return;
        }

        if (chaseAudio != null) chaseAudio.Stop();
        PickNewPatrolTarget();
    }

    private void Update()
    {
        if (mission.IsRespawning)
        {
            StopMoving();
            return;
        }

        bool canSensePlayer = Time.time >= ignorePlayerUntil;
        float distance = canSensePlayer ? mission.HorizontalDistanceToPlayer(transform.position) : float.MaxValue;

        // Switch between patrol and chase.
        if (state == GhostState.Patrol && distance <= detectionRadius)
        {
            SetState(GhostState.Chase);
        }
        else if (state == GhostState.Chase && distance > loseRadius)
        {
            SetState(GhostState.Patrol);
        }

        if (state == GhostState.Chase)
        {
            if (distance <= catchDistance)
            {
                StopMoving();
                mission.CatchPlayer();
                return;
            }
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    // ---------------------------------------------------------------- States

    private void SetState(GhostState newState)
    {
        if (state == newState) return;
        state = newState;

        if (hasChasingParam) animator.SetBool(chasingBoolParameter, state == GhostState.Chase);

        if (chaseAudio != null)
        {
            if (state == GhostState.Chase && !chaseAudio.isPlaying) chaseAudio.Play();
            else if (state == GhostState.Patrol) chaseAudio.Stop();
        }

        if (state == GhostState.Patrol)
        {
            waitTimer = 0f;
            PickNewPatrolTarget();
        }
        else
        {
            repathTimer = 0f; // re-path straight away
        }
    }

    private void Patrol()
    {
        if (waitTimer > 0f)
        {
            StopMoving();
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f) PickNewPatrolTarget();
            return;
        }

        if (UsingAgent)
        {
            if (agent.isStopped) agent.isStopped = false; // resume after a pause / respawn
        }
        else
        {
            FloatTowards(patrolTarget, patrolSpeed);
        }

        if (ReachedPatrolTarget())
        {
            waitTimer = Mathf.Max(0.01f, Random.Range(waitAtPointRange.x, waitAtPointRange.y));
        }
    }

    private void ChasePlayer()
    {
        Vector3 playerPos = mission.PlayerFloorPosition;

        if (UsingAgent)
        {
            // Re-path a few times a second rather than every frame.
            repathTimer -= Time.deltaTime;
            if (repathTimer <= 0f)
            {
                agent.isStopped = false;
                agent.speed = chaseSpeed;
                agent.SetDestination(playerPos);
                repathTimer = 0.2f;
            }
        }
        else
        {
            FloatTowards(playerPos, chaseSpeed);
        }
    }

    // ---------------------------------------------------------------- Movement helpers

    private void PickNewPatrolTarget()
    {
        patrolTarget = GetPatrolPoint();

        if (UsingAgent)
        {
            agent.isStopped = false;
            agent.speed = patrolSpeed;
            agent.SetDestination(patrolTarget);
        }
    }

    private Vector3 GetPatrolPoint()
    {
        // Option A: designer-placed patrol points.
        if (patrolPoints != null && patrolPoints.Length > 0)
        {
            int index = Random.Range(0, patrolPoints.Length);
            if (patrolPoints.Length > 1 && index == lastPatrolPointIndex)
            {
                index = (index + 1) % patrolPoints.Length; // don't pick the same point twice in a row
            }
            lastPatrolPointIndex = index;
            if (patrolPoints[index] != null) return patrolPoints[index].position;
        }

        // Option B: random spot inside the patrol radius.
        for (int attempt = 0; attempt < 15; attempt++)
        {
            Vector2 offset = Random.insideUnitCircle * patrolRadius;
            Vector3 candidate = startPosition + new Vector3(offset.x, 0f, offset.y);

            if (!UsingAgent) return candidate;

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                return hit.position;
            }
        }
        return startPosition;
    }

    private bool ReachedPatrolTarget()
    {
        if (UsingAgent)
        {
            if (agent.pathPending) return false;
            if (agent.pathStatus == NavMeshPathStatus.PathInvalid) return true; // unreachable, pick another
            return agent.remainingDistance <= agent.stoppingDistance + 0.25f;
        }

        Vector3 flat = patrolTarget - transform.position;
        flat.y = 0f;
        return flat.magnitude <= 0.3f;
    }

    /// <summary>Straight-line movement for a ghost with no NavMeshAgent. Keeps its current height.</summary>
    private void FloatTowards(Vector3 target, float speed)
    {
        Vector3 flatTarget = new Vector3(target.x, transform.position.y, target.z);
        Vector3 direction = flatTarget - transform.position;
        if (direction.sqrMagnitude < 0.0001f) return;

        transform.position = Vector3.MoveTowards(transform.position, flatTarget, speed * Time.deltaTime);

        Quaternion look = Quaternion.LookRotation(direction.normalized, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * Time.deltaTime);
    }

    private void StopMoving()
    {
        if (UsingAgent && !agent.isStopped) agent.isStopped = true;
    }

    // ---------------------------------------------------------------- Respawn

    private void HandlePlayerRespawned()
    {
        state = GhostState.Patrol;
        if (hasChasingParam) animator.SetBool(chasingBoolParameter, false);
        if (chaseAudio != null) chaseAudio.Stop();

        if (returnToStartOnRespawn)
        {
            if (UsingAgent) agent.Warp(startPosition);
            else transform.position = startPosition;
            transform.rotation = startRotation;
        }

        ignorePlayerUntil = Time.time + graceAfterRespawn;
        waitTimer = 0f;
        PickNewPatrolTarget();
    }

    // ---------------------------------------------------------------- Editor helpers

    private void OnValidate()
    {
        if (loseRadius < detectionRadius) loseRadius = detectionRadius;
        if (catchDistance < 0.1f) catchDistance = 0.1f;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 centre = Application.isPlaying ? startPosition : transform.position;

        Gizmos.color = new Color(0f, 0.8f, 1f, 0.6f);   // patrol area
        Gizmos.DrawWireSphere(centre, patrolRadius);

        Gizmos.color = Color.yellow;                     // starts chasing inside this
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = new Color(1f, 0.5f, 0f, 0.6f);   // gives up outside this
        Gizmos.DrawWireSphere(transform.position, loseRadius);

        Gizmos.color = Color.red;                        // catch range
        Gizmos.DrawWireSphere(transform.position, catchDistance);
    }
}

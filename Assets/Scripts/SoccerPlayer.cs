using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public enum Team
{
    TeamA,
    TeamB
}

public enum PlayerRole
{
    GoalKeeper,
    Defender,
    Attacker
}

/// <summary>
/// Controls a soccer player with team alignment and specific roles (goalkeeper, defender, attacker).
/// Players wander near their initial home positions, chase the ball when detected,
/// and kick the ball toward their team's attack direction.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class SoccerPlayer : MonoBehaviour
{
    [Header("Team & Role Settings")]
    public Team team = Team.TeamA;
    public PlayerRole role = PlayerRole.Attacker;

    [Tooltip("Maximum angle deviation (in degrees) when kicking the ball towards the attack direction.")]
    [SerializeField] private float kickSpreadAngle = 30f;

    [Header("Wander Settings")]
    [Tooltip("The maximum distance from the player's home position to pick a random wander target (dynamically adjusted by role).")]
    [SerializeField] private float wanderRadius = 10f;

    [Tooltip("Minimum wait time in seconds at each destination before moving again.")]
    [SerializeField] private float minWaitTime = 1f;

    [Tooltip("Maximum wait time in seconds at each destination before moving again.")]
    [SerializeField] private float maxWaitTime = 4f;

    [Header("Soccer Ball Settings")]
    [Tooltip("The tag used to identify the soccer ball GameObject.")]
    [SerializeField] private string ballTag = "SoccerBall";

    [Tooltip("The radius within which the player can detect the soccer ball (dynamically adjusted by role).")]
    [SerializeField] private float ballDetectRadius = 8f;

    [Tooltip("The distance at which the player is close enough to grab/dribble the ball.")]
    [SerializeField] private float ballAttachDistance = 1.5f;

    [Tooltip("The offset distance in front of the player to position the ball while dribbling.")]
    [SerializeField] private float dribbleOffset = 0.8f;

    [Tooltip("How fast (lerp speed) the ball follows the player's dribble position. Higher values = snappier.")]
    [SerializeField] private float ballFollowSpeed = 15f;

    [Header("Kick Settings")]
    [Tooltip("The radius within which the player checks for teammates to pass to when kicking.")]
    [SerializeField] private float teammateDetectRadius = 10f;

    [Tooltip("Minimum time in seconds the player will carry/dribble the ball before kicking it.")]
    [SerializeField] private float minCarryTime = 2f;

    [Tooltip("Maximum time in seconds the player will carry/dribble the ball before kicking it.")]
    [SerializeField] private float maxCarryTime = 5f;

    [Tooltip("Minimum force applied to the ball when kicked.")]
    [SerializeField] private float minKickForce = 5f;

    [Tooltip("Maximum force applied to the ball when kicked.")]
    [SerializeField] private float maxKickForce = 12f;

    [Tooltip("Cooldown time in seconds after kicking the ball before the player can chase it again.")]
    [SerializeField] private float ballChaseCooldown = 3f;

    [Header("Object Refs")]
    public Animator animator;
    public Renderer rend;
    public TextMeshProUGUI nameTag;
    [NonSerialized]
    public NavMeshAgent agent;
    private bool hasAnimatorSpeedParam;
    private Transform goalPos;

    // Tactical positioning
    [NonSerialized]
    public Vector3 homePosition;

    // Soccer ball tracking state
    private GameObject detectedBall;
    private Rigidbody ballRigidbody;
    [NonSerialized]
    public bool isCarryingBall = false;
    private Vector3 lastMoveDirection = Vector3.forward;

    // Timing and cooldowns
    private float nextKickTime;
    private float nextBallDetectTime;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (team == Team.TeamA)
            goalPos = GameManager.Instance.goalA.transform;
        else
            goalPos = GameManager.Instance.goalB.transform;
        
        agent.updateRotation = false; // Prevent NavMeshAgent from automatically rotating the object

        // Cache starting position as home tactical position
        homePosition = transform.position;

        // Tune attributes dynamically based on the role to match expected soccer behaviors
        agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
        agent.avoidancePriority = Random.Range(0, 100);
        TuneRoleParameters();

        StartCoroutine(WanderRoutine());
    }

    private void TuneRoleParameters()
    {
        switch (role)
        {
            case PlayerRole.GoalKeeper:
                wanderRadius = 2f;         // Keep keeper extremely close to the goal line
                ballDetectRadius = 6f;     // Only come off the line if the ball enters the penalty box area
                minWaitTime = 0.5f;
                maxWaitTime = 1.5f;
                break;

            case PlayerRole.Defender:
                wanderRadius = 6f;         // Keep defenders patrolling their home half zone
                ballDetectRadius = 7.5f;     // Detect and block oncoming balls
                break;

            case PlayerRole.Attacker:
                wanderRadius = 12f;        // Allow attackers to wander deep into enemy territory
                ballDetectRadius = 14f;    // Aggressively seek balls
                break;
        }
    }

    private void Update()
    {
        if (!agent.enabled)
            return;

        HandleBallInteraction();
    }

    private void HandleBallInteraction()
    {
        if (isCarryingBall)
        {
            if (detectedBall == null)
            {
                isCarryingBall = false;
                return;
            }

            // Check if it's time to kick the ball
            if (Time.time >= nextKickTime)
            {
                KickBall();
                return;
            }

            // Determine the direction the player is moving
            if (agent.velocity.sqrMagnitude > 0.05f)
            {
                lastMoveDirection = agent.velocity.normalized;
            }
            else if (transform.forward.sqrMagnitude > 0.05f)
            {
                lastMoveDirection = transform.forward;
            }

            // Position the ball in front of the player
            Vector3 targetBallPos = transform.position + lastMoveDirection * dribbleOffset;
            
            // Keep the ball's original Y position to avoid sinking/floating
            targetBallPos.y = detectedBall.transform.position.y;

            // Smoothly lerp the ball toward the target dribble position
            detectedBall.transform.position = Vector3.Lerp(
                detectedBall.transform.position,
                targetBallPos,
                Time.deltaTime * ballFollowSpeed
            );
            return;
        }

        FindAndCheckBall();
    }

    private void FindAndCheckBall()
    {
        // Don't search for a new ball if we are in the post-kick cooldown
        if (Time.time < nextBallDetectTime)
        {
            detectedBall = null;
            return;
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, ballDetectRadius);
        GameObject foundBall = null;
        float closestDist = float.MaxValue;

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag(ballTag))
            {
                // Goalkeeper check: Only pursue the ball if it is within range of the goal home box
                if (role == PlayerRole.GoalKeeper)
                {
                    float distToGoalCenter = Vector3.Distance(homePosition, hit.transform.position);
                    if (distToGoalCenter > ballDetectRadius)
                    {
                        continue; // Ignore ball outside the goalkeeper box
                    }
                }

                SoccerBall ballScript = hit.GetComponent<SoccerBall>();
                if (ballScript.playerAttached != null)
                {
                    if (ballScript.playerAttached.team == this.team || role == PlayerRole.Attacker)
                    {
                        continue;
                    }
                }

                float dist = Vector3.Distance(transform.position, hit.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    foundBall = hit.gameObject;
                }
            }
        }

        if (foundBall != null)
        {
            detectedBall = foundBall;

            // Check if player is close enough to grab/dribble the ball
            if (closestDist <= ballAttachDistance)
            {
                AttachBall();
            }
        }
        else
        {
            detectedBall = null;
        }
    }

    private void AttachBall()
    {
        if (!agent.enabled)
            return;

        ballRigidbody = detectedBall.GetComponent<Rigidbody>();
        
        SoccerBall ballScript = detectedBall.GetComponent<SoccerBall>();
        if (ballScript != null && ballScript.playerAttached)
        {
            return;
        }

        isCarryingBall = true;
        ballScript.playerAttached = this;

        if (ballRigidbody != null)
        {
            // Make it kinematic so it follows the player's movement perfectly
            ballRigidbody.isKinematic = true;
            ballRigidbody.linearVelocity = Vector3.zero;
            ballRigidbody.angularVelocity = Vector3.zero;
        }

        // Schedule the time when the player will kick the ball
        nextKickTime = Time.time + Random.Range(minCarryTime, maxCarryTime);

        // 50/50 chance to charge at the goal or wander with the ball
        if (Random.value < 0.5f)
            RunTowardsGoal();
        else
            SetNewRandomDestination();
    }

    private void KickBall()
    {
        if (detectedBall == null) return;

        // Restore original Rigidbody settings to allow physical simulation again
        if (ballRigidbody != null)
        {
            ballRigidbody.isKinematic = false;
            ballRigidbody.useGravity = true;
        }

        SoccerBall ballScript = detectedBall.GetComponent<SoccerBall>();
        if (ballScript != null)
        {
            ballScript.playerAttached = null;
        }

        // Find nearby teammates
        List<SoccerPlayer> nearbyTeammates = new List<SoccerPlayer>();
        Collider[] hits = Physics.OverlapSphere(transform.position, teammateDetectRadius);
        foreach (Collider hit in hits)
        {
            SoccerPlayer teammate = hit.GetComponent<SoccerPlayer>();
            if (teammate == null)
            {
                teammate = hit.GetComponentInParent<SoccerPlayer>();
            }

            if (teammate != null && teammate != this && teammate.team == this.team)
            {
                if (!nearbyTeammates.Contains(teammate))
                {
                    nearbyTeammates.Add(teammate);
                }
            }
        }

        Vector3 baseDirection;
        bool isPass = false;

        if (nearbyTeammates.Count > 0)
        {
            // Pick a random teammate to kick to
            SoccerPlayer targetTeammate = nearbyTeammates[Random.Range(0, nearbyTeammates.Count)];
            baseDirection = (targetTeammate.transform.position - transform.position).normalized;
            isPass = true;
        }
        else
        {
            // Kick towards attacking direction
            baseDirection = (goalPos.position - transform.position).normalized;
            if (baseDirection.sqrMagnitude < 0.001f)
            {
                baseDirection = transform.forward;
            }
        }

        Vector3 kickDirection = baseDirection;
        if (!isPass)
        {
            // Only apply random spread angle if kicking in the attacking direction
            float randomSpread = Random.Range(-kickSpreadAngle, kickSpreadAngle);
            kickDirection = Quaternion.Euler(0, randomSpread, 0) * baseDirection;
        }

        kickDirection.y = 0; // Flatten on the Y axis to keep the kick horizontal
        kickDirection.Normalize();

        // Position the ball in front of kicking direction
        Vector3 targetBallPos = transform.position + kickDirection * dribbleOffset;
        // Keep the ball's original Y position to avoid sinking/floating
        targetBallPos.y = detectedBall.transform.position.y;
        detectedBall.transform.position = targetBallPos;

        // Apply a random kick force
        float force = Random.Range(minKickForce, maxKickForce);

        if (ballRigidbody != null)
        {
            ballRigidbody.AddForce(kickDirection * force, ForceMode.Impulse);
        }

        // Set cooldown before the player can chase the ball again
        nextBallDetectTime = Time.time + ballChaseCooldown;

        // Reset tracking states
        isCarryingBall = false;
        detectedBall = null;

        // Choose a new wander destination after kicking the ball
        SetNewRandomDestination();
    }

    public IEnumerator WanderRoutine()
    {
        // Set the initial destination immediately
        SetNewRandomDestination();

        while (true && agent.enabled)
        {
            // If chasing the ball and not carrying it yet
            if (detectedBall != null && !isCarryingBall)
            {
                SoccerBall ballScript = detectedBall.GetComponent<SoccerBall>();
                if (ballScript.playerAttached == null)
                {
                    RunTowardsBall();
                }
                else if (ballScript.playerAttached.GetComponent<SoccerPlayer>().team == this.team)
                {
                    RunTowardsGoal();
                }
                else 
                {
                    RunTowardsBall();
                }
            }
            else
            {
                // Goalkeeper-specific logic: Return to the goal line when the ball is not nearby
                if (role == PlayerRole.GoalKeeper)
                {
                    float distToGoal = Vector3.Distance(transform.position, homePosition);
                    if (distToGoal > 2f)
                    {
                        agent.SetDestination(homePosition);
                        agent.isStopped = false;
                        animator.Play("Walk");
                    }
                    else
                    {
                        agent.isStopped = true;
                        animator.Play("Idle");
                    }
                }
                else
                {
                    // Check if the agent has reached its current destination
                    if (!agent.pathPending && agent.remainingDistance <= 2)
                    {
                        // Stop the agent
                        agent.isStopped = true;
                        animator.Play("Idle");

                        // Wait for a random duration
                        float waitTime = Random.Range(minWaitTime, maxWaitTime);
                        yield return new WaitForSeconds(waitTime);

                        // Set a new destination and resume movement
                        SetNewRandomDestination();
                    }
                }
            }

            // Yield control and check again after a short interval to save CPU cycles
            yield return new WaitForSeconds(0.15f);
        }
    }

    private void SetNewRandomDestination()
    {
        if (!agent.enabled)
            return;

        // Wander around home tactical position rather than current position to maintain formation
        Vector3 newDest = GetRandomNavMeshPosition(homePosition, wanderRadius);
        animator.Play("Walk");
        agent.SetDestination(newDest);
        agent.isStopped = false;
    }

    private void RunTowardsGoal()
    {
        if (!agent.enabled)
            return;

        agent.SetDestination(goalPos.position);
        animator.Play("Walk");
        agent.isStopped = false;
    }

    private void RunTowardsBall()
    {
        if (!agent.enabled)
            return;

        agent.SetDestination(detectedBall.transform.position);
        animator.Play("Walk");
        agent.isStopped = false;
    }

    private Vector3 GetRandomNavMeshPosition(Vector3 origin, float distance)
    {
        Vector3 randomDirection = Random.insideUnitSphere * distance;
        randomDirection += origin;

        NavMeshHit navHit;
        // Sample the NavMesh to find a valid position close to our random point
        if (NavMesh.SamplePosition(randomDirection, out navHit, distance, NavMesh.AllAreas))
        {
            return navHit.position;
        }

        return origin; // Fallback to current position if a valid path finding point is not found
    }
}

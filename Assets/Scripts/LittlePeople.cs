using System.Collections;
using UnityEngine;

public class LittlePeople : MonoBehaviour
{
    public enum State
    {
        Roaming,
        Climbing,
        Interacting
    }

    [Header("Movement")]
    public float moveSpeed = 1f;
    public float gravity = 20f;
    public float jumpDownForce = 2f;

    [Header("Behaviour")]
    public float directionChangeChance = 0.0005f;
    public float interactChance = 0.01f;
    [Range(0f, 1f)] public float climbLadderChance = 0.5f;

    [Header("Detection")]
    public Transform groundCheck;
    public float edgeCheckDistance = 0.2f;
    public float ladderDetectRadius = 1f;
    public float interactDetectRadius = 1f;

    [SerializeField]
    private State currentState = State.Roaming;

    public State CurrentState => currentState;

    private CharacterController controller;
    private Animator animator;

    private Vector3 velocity;
    private int moveDirection = 1;

    private Transform currentLadder;
    private Transform ignoredLadder;

    [SerializeField] private float turnCooldown = 2f;

    private float nextTurnTime;
    private float nextDecisionTime;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        moveDirection = Random.value > 0.5f ? 1 : -1;
        MakeNewDecision();
    }

    void Update()
    {
        switch (currentState)
        {
            case State.Roaming:
                UpdateRoaming();
                break;

            case State.Climbing:
                UpdateClimbing();
                break;
        }
    }

    void UpdateRoaming()
    {
        if (Time.time > nextDecisionTime)
        {
            if (Random.value < 0.3f)
                TurnAround();

            MakeNewDecision();
        }

        Vector3 move = transform.right * moveDirection;

        controller.Move(move * moveSpeed * Time.deltaTime);

        if (controller.isGrounded)
        {
            velocity.y = -1f;
        }
        else
        {
            velocity.y -= gravity * Time.deltaTime;
        }

        controller.Move(velocity * Time.deltaTime);

        //animator.SetBool("Walking", true);

        CheckEdge();
        CheckForLadder();
        CheckForInteractable();
    }

    void UpdateClimbing()
    {
        if (currentLadder == null)
        {
            currentState = State.Roaming;
            return;
        }

        velocity.y += moveSpeed * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
        //animator.SetBool("Climbing", true);
    }

    void CheckEdge()
    {
        Vector3 checkPos =
            groundCheck.position +
            transform.right * moveDirection * edgeCheckDistance;

        bool groundAhead =
            Physics.Raycast(
                checkPos,
                Vector3.down,
                1f);

        if (!groundAhead)
        {
            float random = Random.value;

            if (random < 0.5f)
            {
                TurnAround();
            }
            else
            {
                JumpDown();
            }
        }
    }

    void CheckForLadder()
    {
        Collider[] ladders =
            Physics.OverlapSphere(
                transform.position,
                ladderDetectRadius);

        Transform detectedLadder = null;
        foreach (Collider col in ladders)
        {
            if (col.CompareTag("Ladder"))
            {
                detectedLadder = col.transform;
                break;
            }
        }

        if (detectedLadder != null)
        {
            if (detectedLadder != ignoredLadder)
            {
                if (Random.value < climbLadderChance)
                {
                    currentLadder = detectedLadder;
                    currentState = State.Climbing;
                    //animator.SetBool("Climbing", true);
                    //animator.SetBool("Walking", false);
                    ignoredLadder = null;
                }
                else
                {
                    ignoredLadder = detectedLadder;
                }
            }
        }
        else
        {
            ignoredLadder = null;
        }
    }

    void CheckForInteractable()
    {
        if (Random.value > interactChance)
            return;

        Collider[] hits =
            Physics.OverlapSphere(
                transform.position,
                interactDetectRadius);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Interactable"))
            {
                StartCoroutine(InteractRoutine());
                break;
            }
        }
    }

    IEnumerator InteractRoutine()
    {
        currentState = State.Interacting;

        //animator.SetBool("Walking", false);
        //animator.SetTrigger("Interact");

        yield return new WaitForSeconds(
            Random.Range(2f, 5f));

        currentState = State.Roaming;
    }

    void JumpDown()
    {
        velocity.y -= gravity * Time.deltaTime;
    }

    void MakeNewDecision()
    {
        nextDecisionTime = Time.time + Random.Range(2f, 5f);
    }

    void TurnAround()
    {
        if (Time.time < nextTurnTime)
            return;

        nextTurnTime = Time.time + turnCooldown;

        moveDirection *= -1;

        Vector3 scale = transform.localScale;
        //scale.x = Mathf.Abs(scale.x) * moveDirection;
        transform.localScale = scale;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("LadderTop"))
        {
            currentState = State.Roaming;
            ignoredLadder = currentLadder;
            currentLadder = null;

            //animator.SetBool("Climbing", false);
        }
        else if (other.CompareTag("Boundary"))
        {
            TurnAround();
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.CompareTag("Boundary"))
        {
            // Only turn around if we are moving towards the boundary (dot product is negative)
            float dot = Vector3.Dot(transform.right * moveDirection, hit.normal);
            if (dot < -0.1f)
            {
                TurnAround();
            }
        }
    }
}
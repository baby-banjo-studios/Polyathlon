using UnityEngine;
using UnityEngine.Rendering.UI;

public class ScriptedRacer : MonoBehaviour, IReplayable
{
    public Movement[] movementOptions;

    public Transform characterMesh;
    public Transform hips;
    protected PlayerAnimationEvents animEvents;
    protected Movement movement;
    protected Ragdoll ragdoll;
    protected BackpackMount backpackMount;
    protected Rigidbody rb;
    protected Animator anim;
    protected AudioSource audioSource;
    protected float permanentSpeedScale = 1f;

    // TODO just move these out of player classes
    [Header("Sound Effects")]
    public AudioClip bikeSound;
    public AudioClip waterSound;
    public AudioClip equipSound;

    private ReplayManager replayManager;


    protected void Awake()
    {        
        rb = GetComponent<Rigidbody>();
        ragdoll = GetComponentInChildren<Ragdoll>();
        anim = characterMesh.GetComponent<Animator>();
        animEvents = GetComponentInChildren<PlayerAnimationEvents>();

        audioSource = GetComponentInChildren<AudioSource>();
        backpackMount = GetComponentInChildren<BackpackMount>();

        replayManager = FindAnyObjectByType<ReplayManager>();
    }

    protected void OnEnable()
    {
        replayManager?.RegisterReplayable(this);
    }

    protected void OnDisable()
    {        
        replayManager?.UnregisterReplayable(this);
    }

    protected void Start() 
    {
        SetMovementMode(Movement.Mode.Running);
        ragdoll.SetRagdoll(false);
    } 

    protected void Update()
    {
        movement.ApplyAnimation();
    }

    public virtual void SetMovementMode(Movement.Mode mode, bool initial = false)
    {
        switch (mode)
        {
            // case MovementMode.Walking:
            //     break;
            case Movement.Mode.Running:
                movement = movementOptions[(int)Movement.Mode.Running];
                break;
            case Movement.Mode.Jetpacking:
                if (!(movement is Jetpack))
                    movement.Land();
                movement = movementOptions[(int)Movement.Mode.Jetpacking];
                audioSource.clip = equipSound;
                audioSource.Play();
                break;
            case Movement.Mode.Gliding:
                if (!(movement is Glider))
                    movement.Land();
                movement = movementOptions[(int)Movement.Mode.Gliding];
                audioSource.clip = equipSound;
                audioSource.Play();
                break;
            case Movement.Mode.Swimming:
                if (!(movement is Swim))
                    movement.Land();
                movement = movementOptions[(int)Movement.Mode.Swimming];
                audioSource.clip = waterSound;
                audioSource.Play();
                break;
            case Movement.Mode.Biking:
                if (!(movement is Bicycle))
                    movement.Land();
                movement = movementOptions[(int)Movement.Mode.Biking];
                audioSource.clip = bikeSound;
                audioSource.Play();
                break;
            case Movement.Mode.Wheeling:
                if (!(movement is Wheeler))
                    movement.Land();
                movement = movementOptions[(int)Movement.Mode.Wheeling];
                break;
            case Movement.Mode.Noclip:
                if (!(movement is Noclip))
                    movement.Land();
                movement = movementOptions[(int)Movement.Mode.Noclip];
                break;
            case Movement.Mode.GetOffTheBoat:
                movement = movementOptions[(int)Movement.Mode.Running];
                break;
            
        }
        movement.enabled = true;
        movement.PermanentSpeedScale = permanentSpeedScale;
        animEvents.movement = movement;
        anim.speed = movement.PermanentSpeedScale;
        anim.SetInteger("movement_mode", (int)mode % 6);
    }

    // If emphasizeTorso is true, then extra force will be added to the racer's hips
    // when they ragdoll, preventing them from simply retaining their animation pose
    // if hit by a laser midair
    // When newMomentum is 0,0,0, the momentum used will be simply the character's current momentum
    public void Die(bool emphasizeTorso, Vector3 newMomentum = default(Vector3))
    {
        anim.enabled = false;
        ragdoll.SetRagdoll(true);
        Vector3 momentum;
        if (newMomentum == Vector3.zero)
        {
            //momentum = Vector3.ClampMagnitude(velocityBeforePhysicsUpdate, 30);
            momentum = rb.linearVelocity;
        }
        else
        {
            momentum = newMomentum;
        }
        ragdoll.AddMomentum(momentum, emphasizeTorso);
    }

    public void Revive(bool forceRevive = false)
    {
        Vector3 landingPosition = hips.position;
        ragdoll.SetRagdoll(false);
            
        // Re-enable components
        anim.enabled = true;
        rb.isKinematic = false;
        GetComponent<Collider>().enabled = true;

        // Force the position update
        transform.position = landingPosition;
        hips.localPosition = Vector3.zero;

        Physics.SyncTransforms();
    }

    public void Land()
    {
         
    }

    public int RecordReplayId { get; private set; }
    public void LoadFrameData(ref byte[] buffer, ref int offset)
    {
        transform.position = SerializationUtility.ReadVector3(ref buffer, ref offset);
        characterMesh.rotation = SerializationUtility.ReadQuaternion(ref buffer, ref offset);
        rb.linearVelocity = SerializationUtility.ReadVector3(ref buffer, ref offset);
    }

    public void LoadEvent(ref IReplayEvent replayEvent)
    {
        switch (replayEvent.Header.eventType)
        {
            case ReplayEventType.Jump:
                {
                    Debug.Log("Loading JUMP event");
                    anim.SetTrigger("jump");
                }
                break;
            case ReplayEventType.Die:
                {
                    
                }
                break;
            case ReplayEventType.Revive:
                {
                    
                }
                break;
            case ReplayEventType.SetMovementMode:
                {
                    Debug.Log("Loading SET MOVEMENT MODE event");
                    if (replayEvent is SetMovementModeEvent smme)
                    {
                        SetMovementMode(smme.movementMode);
                    }
                }
                break;
            // case ReplayEventType.ObtainItem:
            //     {
                    
            //     }
            //     break;
            case ReplayEventType.UseItem:
                {
                    
                }
                break;
        }
    }
}
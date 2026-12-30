using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.UI;

public class ScriptedRacer : Racer, IReplayable
{
    private LaserCannon backSentryCannon;

    protected override void Awake()
    {        
        base.Awake();
        backSentryCannon = GetComponentInChildren<LaserCannon>(true);
    }

    protected override void OnEnable()
    {
        RaceManager.instance.RegisterNewRacer(this);
    }

    protected override void OnDisable()
    {        
        ReplayManager.UnregisterReplayable(this);
    }

    protected override void Start() 
    {
        base.Start();
    } 

    protected override void Update()
    {
        // explicitly do not call base.Update() - don't want to apply movement
        movement.ApplyAnimation();
    }

    // protected override void FixedUpdate()
    // {
    //     movement.PerformGroundCheck();
    // }

    public override void SetMovementMode(Movement.Mode mode, bool initial = false)
    {
        base.SetMovementMode(mode, initial);
    }

    protected override IEnumerator RevivalEnabler()
    {
        // Don't do anything here - Scripted Racers will be revived via script
        yield return null;
    }

    public void LoadFrameData(ref byte[] buffer, ref int offset)
    {
        transform.position = SerializationUtility.ReadVector3(ref buffer, ref offset);
        transform.rotation = SerializationUtility.ReadQuaternion(ref buffer, ref offset);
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
                    movement.Jump(true, true);
                }
                break;
            case ReplayEventType.Die:
                {
                    Debug.Log("Loading DIE event");
                    if (replayEvent is DieEvent de)
                    {
                        Die(de.emphasizeTorso, de.momentum);
                    }
                }
                break;
            case ReplayEventType.Revive:
                {
                    Debug.Log("Loading REVIVE event");
                    if (replayEvent is ReviveEvent re)
                    {
                        Revive(true);
                        transform.position = re.position;
                    }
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
                    Debug.Log("Loading USE ITEM event");
                    if (replayEvent is UseItemEvent uie)
                    {
                        ItemRegistry reg = ReplayManager.GetItemRegistryByType(uie.item);
                        if (reg != null && reg.itemPrefab != null)
                        {
                            item = reg.itemPrefab;
                            UseItem();
                        }
                    }
                }
                break;
            case ReplayEventType.SetAimTarget:
                {
                    Debug.Log("Loading SET AIM TARGET event");
                    if (replayEvent is SetAimTargetEvent sate)
                    {
                        if (sate.targetReplayableId == 0)
                        {
                            backpackMount.Unequip(BackpackOptions.BackSentry);
                        }
                        else
                        {
                            IReplayable targetReplayable = ReplayManager.GetReplayableById(sate.targetReplayableId);
                            if (targetReplayable != null && targetReplayable is MonoBehaviour mb)
                            {
                                Transform target;
                                if (mb is Racer racer)
                                {
                                    target = racer.hips;
                                }
                                else
                                {
                                    target = mb.transform;
                                }
                                if (backSentryCannon)
                                {
                                    backSentryCannon.SelectTarget(target);
                                    backSentryCannon.StartCoroutine(backSentryCannon.AimCoroutine(true));
                                }
                            }
                        }
                    }
                }
                break;
        }
    }

    public override bool UseItem()
    {
        if (item != null)
        {
            ItemType itemType = item.ItemType;
            switch (itemType)
            {
                case ItemType.SpeedySauce:
                    {
                        // speedy sauce - ok to use
                        item.Use(this);
                    }
                    break;
                case ItemType.Melon:
                case ItemType.Propelon:
                case ItemType.BlueMelon:
                    {
                        // all 3 melons - don't spawn anything, a different ReplayEvent spawns scripted melons
                    }
                    break;
                case ItemType.TrafficCone:
                    {
                        // tentatively ok to spawn this normally
                        item.Use(this);
                    }
                    break;
                case ItemType.StopSign:
                    {
                        // not ok to spawn normally
                        item.Use(this);
                    }
                    break;
                case ItemType.JumpSplosion:
                    {
                        // just play the animation but do not actually propel anything
                        // also need to instantiate it so that the shared JS asset is not modified
                        JumpSplosionItem jsi = Instantiate(item.gameObject).GetComponent<JumpSplosionItem>();
                        jsi.explosionRange = 0f;
                        jsi.Use(this);
                    }
                    break;
                case ItemType.BackSentry:
                    {
                        // equip the back sentry item and it will be 
                        backpackMount.Equip(BackpackOptions.BackSentry);
                    }
                    break;
                default:
                    {
                        return false;                        
                    }
            }
            return true;
        }
        return false;
    }
}
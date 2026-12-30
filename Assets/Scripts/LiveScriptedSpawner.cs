using UnityEngine;

public class LiveScriptedSpawner : MonoBehaviour
{
    public GameObject livePrefab;
    public GameObject scritpedPrefab;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    { 
    }

    public void Spawn(bool live)
    {
        if (live)
        {
            Instantiate(livePrefab, transform.position, transform.rotation);

        }
        // else
        // {
        //     GameObject prefab = Instantiate(scritpedPrefab, transform.position, transform.rotation);
        //     if (prefab.TryGetComponent(out ScriptedProp prop))
        //     {
        //         if (replayManager != null)
        //         {
        //             replayManager.RegisterReplayable(prop)
        //         }
        //     }
        // }
    }
}
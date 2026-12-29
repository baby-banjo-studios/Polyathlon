using System.Collections;
using UnityEngine;

public class PropellerRotate : MonoBehaviour
{
    [SerializeField]
    protected Transform propellor;
    [SerializeField]
    protected float rotRate = 720f;
    [SerializeField]
    protected AudioSource audioSource;
    protected bool active = true;
    [SerializeField]
    protected float windDownTime = 5f;

    private void Awake()
    {
        if (propellor != null && audioSource == null)
        {
            audioSource = propellor.GetComponent<AudioSource>();
        }
    }

    private void Update()
    {       
        if (active)
        {
            propellor.Rotate(rotRate * Time.deltaTime, 0f, 0f);
        }
    }

    public void WindDown()
    {
        active = false;
        StartCoroutine(WindDownCoroutine());
    }    
    
    private IEnumerator WindDownCoroutine()
    {
        float elapsedTime = 0f;
        float startingVol = audioSource.volume;
        while (elapsedTime <= windDownTime)
        {
            elapsedTime += Time.deltaTime;
            
            float currRotRate = Mathf.Lerp(rotRate, 0f, elapsedTime / windDownTime);
            propellor.Rotate(currRotRate * Time.deltaTime, 0f, 0f);

            float volume = Mathf.Lerp(startingVol, 0f, elapsedTime / windDownTime);
            audioSource.volume = volume;

            yield return null;
        }
        audioSource.Stop();
    }
}
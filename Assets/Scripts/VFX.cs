using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VFX : MonoBehaviour
{
    [SerializeField] private RectTransform screenOverlayCanvas;
    [SerializeField] private RectTransform overlayScaleTransform;
    [SerializeField] private RectTransform unscaledOverlayCanvas;
    [SerializeField] private RectTransform unscaledOCSplitscreenMask;
    private Vector2 startingOCSplitscreenMaskSizeDelta;

    [SerializeField] private RectTransform cameraSpaceCanvas;
    [SerializeField] private Camera playerCam;
    [SerializeField] private Camera vfxCam;
    public GameObject speedLinesObj;
    public Image damageImage;
    public float damageFadeTime = 1f;

    [SerializeField] private GameObject targetLockObj;
    private Transform target;
    private bool targeting;
    private float damageElapsedTime = 0f;
    private bool isShowingDamage = false;

    private void Awake()
    {
        startingOCSplitscreenMaskSizeDelta = unscaledOCSplitscreenMask.sizeDelta;
    }

    private void Start()
    {
        SetSpeedLines(false);   
        SetTarget(null);
    }

    public void SetPlayerIndex(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex > 3)
        {
            Debug.LogError(string.Format("VFX cannot accomodate player index {0}", playerIndex));
        }
        else
        {
            int layer = LayerMask.NameToLayer(string.Format("VFX_{0}", playerIndex + 1));
            if (layer < 0)
            {
                Debug.LogError(string.Format("layer VFX_{0} not found", playerIndex + 1));
            }
            else
            {
                int layerMask = 1 << layer;
                vfxCam.cullingMask = layerMask;
                speedLinesObj.layer = layer;
            }
        }
    }

    private void Update()
    {
        if (target != null && targeting)
        {
            Vector3 viewportPos = playerCam.WorldToViewportPoint(target.position);
            // if viewportPos.z is negative, then the target is not visible in the frame of the camera
            if (viewportPos.z >= 0)
            {
                targetLockObj.SetActive(true);
                float canvasX = playerCam.rect.x + viewportPos.x * playerCam.rect.width;
                float canvasY = playerCam.rect.y + viewportPos.y * playerCam.rect.height;
                Vector3 finalPosition = new Vector3(canvasX * unscaledOverlayCanvas.sizeDelta.x, canvasY * unscaledOverlayCanvas.sizeDelta.y, 0);
                targetLockObj.transform.position = finalPosition;
            }
            else
            {
                targetLockObj.SetActive(false);
            }
        }
    }

    public void SetScale(RectTransform referenceRectTransform)
    {
        overlayScaleTransform.pivot = referenceRectTransform.pivot;
        overlayScaleTransform.anchorMax = referenceRectTransform.anchorMax;
        overlayScaleTransform.anchorMin = referenceRectTransform.anchorMin;
        overlayScaleTransform.anchoredPosition = referenceRectTransform.anchoredPosition;
        overlayScaleTransform.localScale = referenceRectTransform.localScale;
        overlayScaleTransform.sizeDelta = referenceRectTransform.sizeDelta;
    }

    public void SetOverlayMask(int playerIndex, int maxPlayers)
    {
        SplitscreenUtility.ScaleTransform(unscaledOCSplitscreenMask, playerIndex, maxPlayers, startingOCSplitscreenMaskSizeDelta);
    }

    public void SetSpeedLines(bool enable)
    {
        speedLinesObj.SetActive(enable);
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
        if (target == null)
        {
            targeting = false;
            targetLockObj.SetActive(false);
        }   
        else
        {
            targeting = true;
            targetLockObj.SetActive(true);
        }
    }

    public void ShowDamage()
    {
        damageElapsedTime = 0f;
        isShowingDamage = true;

        // Stop any previous fade so two don't both try to modify damageImage.color
        StopCoroutine(ShowDamageCoroutine()); 
        StartCoroutine(ShowDamageCoroutine());
    } 

    private void OnEnable()
    {
        // If we were mid-fade when disabled for photo mode, pick up where we left off
        if (isShowingDamage && damageElapsedTime < damageFadeTime)
        {
            StartCoroutine(ShowDamageCoroutine());
        }
    }

    private IEnumerator ShowDamageCoroutine()
    {
        Color opaque = new Color(damageImage.color.r, damageImage.color.g, damageImage.color.b, 1f);
        Color transparent = new Color(damageImage.color.r, damageImage.color.g, damageImage.color.b, 0f);

        while (damageElapsedTime < damageFadeTime)
        {
            damageElapsedTime += Time.deltaTime;
            damageImage.color = Color.Lerp(opaque, transparent, damageElapsedTime / damageFadeTime);
            yield return null;
        }

        damageImage.color = transparent;
        isShowingDamage = false;
    }
}
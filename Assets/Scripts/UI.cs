using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

//[RequireComponent(typeof(Racer))]
public class UI : MonoBehaviour
{
    [SerializeField]
    private GameObject gameHUD;
    [SerializeField]
    private GameObject pauseMenu;
    [SerializeField]
    private SettingsUI settingsMenu;

    [SerializeField]
    private GameObject debugConsole;

    [SerializeField]
    protected Selectable firstSelectable;

    public TextMeshProUGUI positionText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI centerText;
    public TextMeshProUGUI itemText;
    public TextMeshProUGUI speedValueText;
    public TextMeshProUGUI speedUnitText;
    [SerializeField]
    private SpeedUnits speedUnit;
    public Image itemImage;

    public RectTransform scaleTransform;
    
    public Sprite defaultItemSprite;
    private Racer racer;
    [SerializeField]
    private VFX vfx;

    private bool isPrimaryUI;
    private static UI primaryUI;
    private static bool isPrimaryTaken = false;
    private Vector2 maxScreenSize;

    private void Awake()
    {
        // if (!isPrimaryTaken)
        // {
        //     primaryUI = this;
        //     isPrimaryUI = true;
        //     isPrimaryTaken = true;

        // }
        isPrimaryUI = !isPrimaryTaken;
        isPrimaryUI = true; // solve this bug later its 4:04 AM
        isPrimaryTaken = true;

        pauseMenu.SetActive(false);
        settingsMenu.gameObject.SetActive(false);

        SetSpeedUnit((SpeedUnits)PlayerPrefs.GetInt(PlayerPrefsKeys.SPEED_UNITS, 0));

        if (TryGetComponent(out CanvasScaler canvasScaler))
        {
            maxScreenSize = canvasScaler.referenceResolution;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        racer = GetComponentInParent<Racer>();
        SetItemImage(null);
        StartCoroutine(StartRace());
        
        if (RaceManager.IsTrainingCourse)
        {
            timeText.enabled = false;
            positionText.enabled = false;
        }
        
        SetDebugConsole(false);

        settingsMenu.InitializeEmbedded(((PlayerController)racer).ControlScheme);
    }

    // Update is called once per frame
    void Update()
    {
        if (!racer.isFinished && !RaceManager.IsTrainingCourse)
        {
            int pos = RaceManager.GetPosition(this.racer);
            switch (pos)
            {
                case 1:
                    positionText.text = pos + "st";
                    break;
                case 2:
                    positionText.text = pos + "nd";
                    break;
                case 3:
                    positionText.text = pos + "rd";
                    break;
                default:
                    positionText.text = pos + "th";
                    break;
            }
            timeText.text = FormatTime(RaceManager.ElapsedTime);
        }

        SetSpeed(racer.Speed);
    }

    public void SetScale(int player, int maxPlayers)
    {
        SplitscreenUtility.ScaleTransform(scaleTransform, player, maxPlayers, maxScreenSize);
        
        // also set scaleTransform on VFX
        vfx.SetScale(scaleTransform);
        vfx.SetPlayerIndex(player);
        vfx.SetOverlayMask(player, maxPlayers);
    }

    public void UpdateControlsText(PlayerInput playerInput)
    {
        //InputActionMap actionMap = playerInput.actions.FindActionMap("PhotoMode");
        InputActionMap actionMap = playerInput.currentActionMap;
        InputAction itemAction = actionMap.FindAction("Item");
        if (itemAction != null)
        {
            string itemButton = GamepadUtility.GetButtonFromInput(itemAction, playerInput.currentControlScheme);
            if (RaceManager.RespawnOnUse)
            {
                itemText.text = string.Format("[{0}] Respawn", itemButton);
                itemText.gameObject.SetActive(true);
            }
            else
            {
                itemText.text = string.Format("[{0}] Use", itemButton);
            }
        }
        else
        {
            itemText.gameObject.SetActive(false);
        }
    }

    /*  returns time in the form "minutes:seconds.milliseconds" */
    public static string FormatTime(float seconds)
    {
        int mm = ((int)(seconds / 60));
        int ss = ((int)(seconds % 60));
        int ms = ((int)((seconds - ss - 60 * mm) * 1000));
    
        return mm.ToString("D2")  + ":" + ss.ToString("D2") + "." + ms.ToString("D3");;
    }

    /*  sets the item image to the specified sprite */
    public void SetItemImage(Sprite icon)
    {
        if (icon == null)
        {
            // itemImage.sprite = defaultItemSprite;
            itemImage.gameObject.SetActive(false);
            if (!RaceManager.RespawnOnUse)
            {
                itemText.gameObject.SetActive(false);
            }
        }
        else
        {
            itemImage.gameObject.SetActive(true);
            itemText.gameObject.SetActive(true);
            itemImage.sprite = icon;
            //itemText.text = "Use Item: Left Trigger (Gamepad)\nRight/Left Click (Mouse)";
        }
    }

    public void ReviveText(bool val)
    {
        centerText.gameObject.SetActive(val);
        centerText.text = "Jump to Revive!";
    }

    public void SetSpeedUnit(SpeedUnits unit)
    {
        speedUnit = unit;
        switch (unit)
        {
            case SpeedUnits.MilesPerHour:
            {
                speedUnitText.text = "MPH";
            }
            break;
            case SpeedUnits.KilometersPerHour:
            {
                speedUnitText.text = "KPH";
            }
            break;
            case SpeedUnits.MetersPerSecond:
            {
                speedUnitText.text = "M/s";
            }
            break;
            case SpeedUnits.Knots:
            {
                speedUnitText.text = "Knots";
            }
            break;
            case SpeedUnits.FurlongsPerFortnite:
            {
                speedUnitText.text = "Fur/Ftn";
            }
            break;
            default:
            {
                speedUnitText.text = "";
                Debug.Log("Unknown unit " + unit);
            }
            break;
        }
    }

    public void SetSpeed(float velocity_mps)
    {
        float convertedSpeed;
        switch (speedUnit)
        {
            case SpeedUnits.MilesPerHour:
            {
                convertedSpeed = velocity_mps * 2.23694f;
            }
            break;
            case SpeedUnits.KilometersPerHour:
            {
                convertedSpeed = velocity_mps * 3.6f;
            }
            break;
            case SpeedUnits.MetersPerSecond:
            {
                convertedSpeed = velocity_mps;
            }
            break;
            case SpeedUnits.Knots:
            {
                convertedSpeed = velocity_mps * 1.94384f;
            }
            break;
            case SpeedUnits.FurlongsPerFortnite:
            {
                convertedSpeed = velocity_mps * 6012.87f;
            }
            break;
            default:
            {
                convertedSpeed = velocity_mps;
            }
            break;
        }
        speedValueText.text = convertedSpeed.ToString("F0");
    }

    public void SetPauseMenu(bool active)
    {
        pauseMenu.SetActive(active);
        settingsMenu.gameObject.SetActive(false);
        if (active)
        {
            // receivedFirstNavEvent = false;
            if (((PlayerController)racer).ControlScheme == ControlScheme.Gamepad)
            {
                EventSystem.current.sendNavigationEvents = true;
                firstSelectable.Select();
            }
            else
            {
                EventSystem.current.sendNavigationEvents = false;
                EventSystem.current.SetSelectedGameObject(null);
                //Debug.Log("NO nav events");
            }
        }
    }

    public void SetDebugConsole(bool active)
    {
        debugConsole.SetActive(active);
    }

    public void SetGameHUD(bool active)
    {
        gameHUD.SetActive(active);
    }

    public void OnResume()
    {
        RaceManager.TogglePause((PlayerController)racer);
    }

    public void OnPhotoMode()
    {
        RaceManager.TogglePhotoMode();
        // if (RaceManager.TogglePhotoMode())
        // {
        //     pauseMenu.SetActive(!RaceManager.IsPhotoMode);
        //     gameHUD.SetActive(!RaceManager.IsPhotoMode);
        // }
    }

    public void OnSettingsEnter()
    {
        pauseMenu.SetActive(false);
        settingsMenu.gameObject.SetActive(true);
    }

    public void OnSettingsExit()
    {
        pauseMenu.SetActive(true);
        settingsMenu.gameObject.SetActive(false);
        if (((PlayerController)racer).ControlScheme == ControlScheme.Gamepad)
        {
            firstSelectable.Select();
        }
    }

    public void OnReturnToMenu()
    {        
        if (RaceManager.TogglePause((PlayerController)racer))
        {
            RaceManager.ReturnToMenu();
        }
    }

    public void OnNavigate(Vector2 input)
    {
        if (EventSystem.current.currentSelectedGameObject == null)
        {
            firstSelectable.Select();
            EventSystem.current.sendNavigationEvents = false;
        }
    }
    public void OnSubmit()
    {
        if (EventSystem.current.currentSelectedGameObject.TryGetComponent(out Button button))
        {
            button.onClick.Invoke();
        }
    }

    public void OnCancel()
    {
        // TODO revisit when nested menus added
        OnResume();
    }

    private IEnumerator StartRace()
    {
        centerText.gameObject.SetActive(true);
        float elapsedTime;
        for (int i = 3; i > 0; i--)
        {   
            elapsedTime = 0f;
            centerText.text = i.ToString();
            centerText.rectTransform.localScale = Vector3.one;
            while (elapsedTime < 1f)
            {
                float scale = Mathf.Lerp(1f, 0.5f, elapsedTime);
                centerText.rectTransform.localScale = new Vector3(scale, scale, 1);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }

        if (isPrimaryUI)
        {
            RaceManager.StartRace();
        }
        
        centerText.text = "Go!";
        centerText.rectTransform.localScale = Vector3.one;
        elapsedTime = 0f;
        while (elapsedTime < 2f)
        {
            float scale = Mathf.Lerp(1f, 0.5f, elapsedTime);
            centerText.rectTransform.localScale = new Vector3(scale, scale, 1);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        centerText.gameObject.SetActive(false);
    }

    public IEnumerator FinishRace()
    {
        positionText.gameObject.SetActive(false);
        timeText.gameObject.SetActive(false);
        itemImage.gameObject.SetActive(false);
        speedUnitText.gameObject.SetActive(false);
        speedValueText.gameObject.SetActive(false);
        centerText.gameObject.SetActive(true);
        centerText.text = "Finished!";
        centerText.rectTransform.localScale = Vector3.one;
        float elapsedTime = 0f;
        while (elapsedTime < 2f)
        {
            float scale = Mathf.Lerp(1f, 0.5f, elapsedTime);
            centerText.rectTransform.localScale = new Vector3(scale, scale, 1);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        centerText.gameObject.SetActive(false);
    }
}

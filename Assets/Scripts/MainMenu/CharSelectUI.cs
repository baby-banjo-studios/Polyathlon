using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharSelectUI : BaseMenuUI
{
    public int maxLocalPlayers = 4;

    [SerializeField]
    private CharacterList characterList;
    
    public GridEntry entryTemplate;
    private List<GridEntry> entries;
    public Transform entryParent;
    public Selector selectorTemplate;
    public Transform selectorParent;
    public Transform playerReadyParent;
    public PlayerReadyIndicator playerReadyTemplate;
    //private Dictionary<MainMenuPlayer, BaseSelector> selectors;
    private List<Selector> selectors;
    private List<MainMenuPlayer> players;
    private List<PlayerReadyIndicator> indicators;
    [SerializeField]
    private CharSelectPreview singleplayerPreview;
    [SerializeField]
    private List<CharSelectPreview> multiplayerPreviews;
    [SerializeField]
    private AllReadyOverlay allReadyOverlay;

    protected override void Awake()
    {
        base.Awake();
        
        entries = new List<GridEntry>();
        selectors = new List<Selector>(maxLocalPlayers);
        players = new List<MainMenuPlayer>(maxLocalPlayers);
        indicators = new List<PlayerReadyIndicator>(maxLocalPlayers);

        // clear out any children left in scene??
        foreach (Transform child in entryParent)
        {
            Destroy(child.gameObject);
        }
        foreach (Transform child in selectorParent)
        {
            Destroy(child.gameObject);
        }

        foreach (CharacterRegistry character in characterList.GetCharacters())
        {
            AddCharacter(character);
        }

        for (int i = 0; i < maxLocalPlayers; i++)
        {
            Selector selector = Instantiate(selectorTemplate, selectorParent);
            selector.Initialize(i, string.Format("P{0}", i + 1));
            selector.SetActive(false);
            selectors.Add(selector);

            PlayerReadyIndicator indicator = Instantiate(playerReadyTemplate, playerReadyParent);
            indicator.Initialize(i + 1);
            indicators.Add(indicator);

            players.Add(null);
        }
            
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)entryParent.transform);
        Canvas.ForceUpdateCanvases();

        allReadyOverlay.SetActive(false);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (raceSettings.mode == GameMode.TimeTrials)
        {
            singleplayerPreview.gameObject.SetActive(true);
            foreach (CharSelectPreview p in multiplayerPreviews)
            {
                p.gameObject.SetActive(false);
            }
            for (int i = 1; i < indicators.Count; i++)
            {
                indicators[i].gameObject.SetActive(false);
            }
        }
        else
        {
            singleplayerPreview.gameObject.SetActive(false);
            foreach (CharSelectPreview p in multiplayerPreviews)
            {
                p.gameObject.SetActive(true);
            }
            for (int i = 1; i < indicators.Count; i++)
            {
                indicators[i].gameObject.SetActive(true);
            }
        }
    }

    public override void Reset()
    {
        base.Reset();
        
        allReadyOverlay.SetActive(false);
        foreach (Selector selector in selectors)
        {
            selector.Unlock();
            selector.SetActive(false);
        }

        foreach (PlayerReadyIndicator indicator in indicators)
        {
            indicator.RemovePlayer();
        }

        singleplayerPreview.SelectCharacter(null);
        foreach (CharSelectPreview preview in multiplayerPreviews)
        {
            preview.SelectCharacter(null);
        }

        foreach (GridEntry entry in entries)
        {
            entry.SetMouseSelector(null);
            entry.Reset();
        }

        for (int i = 0; i < maxLocalPlayers; i++)
        {
            players[i] = null;
        }
        for (int i = 0; i < Mathf.Min(mainMenuUI.players.Count, maxLocalPlayers); i++)
        {
            AddPlayer(mainMenuUI.players[i]);
        }

        raceSettings.ClearPlayerChoices();
    }

    public override void Navigate(MainMenuPlayer player, Vector2 input)
    {
        Selector selector = GetSelectorForPlayer(player);
        if (selector != null)
        {
            if (selector.selectedEntry != null && !selector.Locked)
            {
                Selectable nextButton = null;
                if (input.x > 0)
                {
                    nextButton = selector.selectedEntry.Button.FindSelectableOnRight();
                }
                else if (input.x < 0)
                {
                    nextButton = selector.selectedEntry.Button.FindSelectableOnLeft();
                }
                else if (input.y > 0)
                {
                    nextButton = selector.selectedEntry.Button.FindSelectableOnUp();
                }
                else if (input.y < 0)
                {
                    nextButton = selector.selectedEntry.Button.FindSelectableOnDown();
                }

                if (nextButton != null)
                {
                    GridEntry nextEntry = nextButton.GetComponent<GridEntry>();
                    if (nextEntry != null)
                    {
                        selector.selectedEntry.RemoveSelector(selector);
                        selector.selectedEntry = nextEntry;
                        selector.selectedEntry.AddSelector(selector, false);
                        
                        CharSelectPreview preview = GetPreviewForPlayer(player);
                        if (preview != null)
                        {
                            preview.SelectCharacter((CharacterRegistry)selector.selectedEntry.Registry);
                        }
                    }    
                }
            }
        }
    }

    public override void Submit(MainMenuPlayer player)
    {
        Selector selector = GetSelectorForPlayer(player);
        if (selector != null)
        {
            if (!selector.Locked)
            {
                selector.Lock();
                indicators[player.PlayerNum].Ready();
                
                UpdateReadyOverlay();
            }
        }
    }

    public override void Cancel(MainMenuPlayer player)
    {
        Selector selector = GetSelectorForPlayer(player);
        if (selector != null)
        {
            int numPlayers = 0;
            foreach (PlayerReadyIndicator indicator in indicators)
            {
                if (!indicator.IsFree)
                {
                    numPlayers++;
                }
            }

            if (selector.Locked)
            {
                selector.Unlock();
                indicators[player.PlayerNum].Unready();
                UpdateReadyOverlay();
            }
            else
            {
                if (numPlayers > 1)
                {
                    indicators[player.PlayerNum].RemovePlayer();
                    RemovePlayer(player);
                }
                else
                {
                    mainMenuUI.TransitionToPreviousMode();
                }
            }
        }
    }

    public override void Confirm(MainMenuPlayer player)
    {
        if (player.IsPrimary())
        {
            if (AllSelectorsLocked())
            {
                for (int i = 0; i < maxLocalPlayers; i++)
                {
                    if (selectors[i].Active && players[i] != null)
                    {
                        raceSettings.AddPlayerChoice(selectors[i].SelectorIndex,
                                                     (CharacterRegistry)selectors[i].selectedEntry.Registry,
                                                     players[i].ControlScheme,
                                                     players[i].InputDevices);
                    }
                }

                switch (raceSettings.mode)
                {
                    case GameMode.Racing:
                        {
                            mainMenuUI.TransitionToMode(MenuMode.RaceSettings);
                        }
                        break;
                    case GameMode.TimeTrials:
                        {
                            mainMenuUI.TransitionToMode(MenuMode.StageSelect);
                        }
                        break;
                    case GameMode.Battle:
                        {
                            mainMenuUI.TransitionToMode(MenuMode.BattleSettings);
                        }
                        break;
                    case GameMode.Training:
                        {
                            mainMenuUI.TransitionToMode(MenuMode.TrainingSelect);
                        }
                        break;
                }
            }
        }
    }

    private bool AllSelectorsLocked()
    {
        foreach (Selector selector in selectors)
        {
            if (selector.Active && !selector.Locked)
            {
                return false;
            }
        }
        return true;
    }

    private void UpdateReadyOverlay()
    {
        
        if (AllSelectorsLocked())
        {
            allReadyOverlay.SetControlScheme(mainMenuUI.PrimaryControlScheme);
            allReadyOverlay.SetActive(true);
        }
        else
        {
            allReadyOverlay.SetActive(false);
        }
    }

    private void AddCharacter(CharacterRegistry character)
    {
        GridEntry entry = Instantiate(entryTemplate, entryParent);
        entry.Initialize(character, character.displayName, character.icon, maxLocalPlayers, 0, OnGridEntrySelected); // TODO get row index
        entries.Add(entry);
        if (firstSelectable == null)
        {
            firstSelectable = entry.Button;
        }
    }

    public void AddPlayer(MainMenuPlayer player)
    {
        if (players[player.PlayerNum] == null)
        {
            players[player.PlayerNum] = player;

            Selector selector = GetSelectorForPlayer(player);
            if (selector != null)
            {
                selector.SetActive(true);
                if (player.ControlScheme == ControlScheme.Keyboard)
                {
                    foreach (GridEntry entry in entries)
                    {
                        entry.SetMouseSelector(GetSelectorForPlayer(player));
                    }
                }
                
                // assign to unique character
                foreach (GridEntry entry in entries)
                {
                    if (entry.SelectorCount == 0)
                    {
                        entry.AddSelector(selector, false);
                        selector.selectedEntry = entry;
                        CharSelectPreview preview = GetPreviewForPlayer(player);
                        if (preview != null)
                        {
                            preview.SelectCharacter((CharacterRegistry)entry.Registry);
                        }
                        break;
                    }
                
                }
            }

            PlayerReadyIndicator indicator = GetIndicatorForPlayer(player);
            {
                if (indicator.IsFree)
                {
                    indicator.AddPlayer(player.ControlScheme);
                }
            }

            UpdateReadyOverlay();
        }
    }

    public void RemovePlayer(MainMenuPlayer player)
    {
        if (players[player.PlayerNum] != null)
        {
            players[player.PlayerNum] = null;

            if (player.ControlScheme == ControlScheme.Keyboard)
            {
                foreach (GridEntry entry in entries)
                {
                    entry.SetMouseSelector(null);
                }
            }

            CharSelectPreview preview = GetPreviewForPlayer(player);
            if (preview != null)
            {
                preview.SelectCharacter(null);
            }

            UpdateReadyOverlay();
            Selector selector = GetSelectorForPlayer(player);
            if (selector != null)
            {
                if (selector.selectedEntry != null)
                {
                    selector.selectedEntry.RemoveSelector(selector);
                }
                selector.SetActive(false);
            }

            player.Exit();
        }
    }

    private Selector GetSelectorForPlayer(MainMenuPlayer player)
    {
        if (player.PlayerNum >= 0 && player.PlayerNum < maxLocalPlayers)
        {
            return selectors[player.PlayerNum];
        }
        return null;
    }
    private PlayerReadyIndicator GetIndicatorForPlayer(MainMenuPlayer player)
    {
        if (player.PlayerNum >= 0 && player.PlayerNum < maxLocalPlayers)
        {
            return indicators[player.PlayerNum];
        }
        return null;
    }
    private CharSelectPreview GetPreviewForPlayer(MainMenuPlayer player)
    {
        if (player.PlayerNum >= 0 && player.PlayerNum < maxLocalPlayers)
        {
            if (raceSettings.mode == GameMode.TimeTrials)
            {
                return singleplayerPreview;
            }
            else
            {
                return multiplayerPreviews[player.PlayerNum];
            }
        }
        return null;
    }

    protected void OnGridEntrySelected(GridEntry gridEntry, BaseEventData eventData)
    {
        MainMenuPlayer player = eventData.currentInputModule.GetComponent<MainMenuPlayer>();
        Selector selector = GetSelectorForPlayer(player);
        if (player != null && player.ControlScheme == ControlScheme.Keyboard && selector != null && !selector.Locked)
        {
            CharSelectPreview preview = GetPreviewForPlayer(player);
            if (preview != null)
            {
                preview.SelectCharacter((CharacterRegistry)gridEntry.Registry);
            }
        }
    }

}
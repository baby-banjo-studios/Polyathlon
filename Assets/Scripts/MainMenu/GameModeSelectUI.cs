using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameModeSelectUI : BaseMenuUI
{
    
    public void OnRacingClicked()
    {
        raceSettings.mode = GameMode.Racing;
        mainMenuUI.TransitionToMode(MenuMode.CharacterSelect);
    }
    public void OnTimeTrialsClicked()
    {
        raceSettings.mode = GameMode.TimeTrials;
        mainMenuUI.TransitionToMode(MenuMode.CharacterSelect);
    }
    public void OnBattleClicked()
    {
        raceSettings.mode = GameMode.Training;
        mainMenuUI.TransitionToMode(MenuMode.CharacterSelect);
    }
    public void OnTrainingClicked()
    {
        raceSettings.mode = GameMode.Training;
        mainMenuUI.TransitionToMode(MenuMode.CharacterSelect);
    }
}
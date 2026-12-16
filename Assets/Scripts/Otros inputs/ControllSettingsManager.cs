using System;
using UnityEngine;

public enum ControlMode
{
    Classic = 0,
    Swipe = 1,
    Buttons = 2
}

public static class ControlSettingsManager
{
    private const string CONTROL_MODE_KEY = "SelectedControlMode";
    public static event Action<ControlMode> OnControlModeChanged;

    public static ControlMode CurrentMode
    {
        get => (ControlMode)PlayerPrefs.GetInt(CONTROL_MODE_KEY, 0);
        set
        {
            PlayerPrefs.SetInt(CONTROL_MODE_KEY, (int)value);
            PlayerPrefs.Save();
            OnControlModeChanged?.Invoke(value);
        }
    }
}
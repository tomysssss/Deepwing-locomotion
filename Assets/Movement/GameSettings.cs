using UnityEngine;

/// <summary>Choices made on the computer, saved on this device. (Multiplayer will send the name to others.)</summary>
public static class GameSettings
{
    public const int Snap = 0, Smooth = 1, NoTurn = 2;

    public static string Name
    {
        get => PlayerPrefs.GetString("Name", "DRAGON");
        set { PlayerPrefs.SetString("Name", value); PlayerPrefs.Save(); }
    }
    public static int TurnMode
    {
        get => PlayerPrefs.GetInt("TurnMode", Snap);
        set { PlayerPrefs.SetInt("TurnMode", value); PlayerPrefs.Save(); }
    }
    public static int TurnSpeed   // 1 to 5
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt("TurnSpeed", 3), 1, 5);
        set { PlayerPrefs.SetInt("TurnSpeed", Mathf.Clamp(value, 1, 5)); PlayerPrefs.Save(); }
    }
    public static int CameraMode   // Spectator: your view, third, selfie, hand
    {
        get => PlayerPrefs.GetInt("CameraMode", 0);
        set { PlayerPrefs.SetInt("CameraMode", value); PlayerPrefs.Save(); }
    }
    public static int CameraZoom   // field of view
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt("CameraZoom", 70), 30, 100);
        set { PlayerPrefs.SetInt("CameraZoom", Mathf.Clamp(value, 30, 100)); PlayerPrefs.Save(); }
    }
    public static string MicDevice   // empty = pick automatically
    {
        get => PlayerPrefs.GetString("MicDevice", "");
        set { PlayerPrefs.SetString("MicDevice", value); PlayerPrefs.Save(); }
    }
    public static float MicBoost   // higher = a quieter voice moves the face
    {
        get => Mathf.Clamp(PlayerPrefs.GetFloat("MicBoost", 1f), 0.5f, 4f);
        set { PlayerPrefs.SetFloat("MicBoost", Mathf.Clamp(value, 0.5f, 4f)); PlayerPrefs.Save(); }
    }
    public static bool Mic
    {
        get => PlayerPrefs.GetInt("Mic", 1) == 1;
        set { PlayerPrefs.SetInt("Mic", value ? 1 : 0); PlayerPrefs.Save(); }
    }
}

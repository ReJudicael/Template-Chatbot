//-----------------------------------------------------------------------
// <copyright file="Route.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using System.IO;
using System.Linq;
using Expression;
using TAVU;
using UnityEngine;

[CreateAssetMenu(fileName = "Route", menuName = "TAVU/Route/Route", order = 1)]
public class Route : ScriptableObject, IPlayerPrefs
{
    [SerializeField] private Character character;
    [SerializeField] private TextAsset chatAsset;
    [SerializeField] private string theme;
    [SerializeField] private string by;
    [SerializeField] private string url;
    [SerializeField] private Location location;
    [SerializeField] private ABagMedia[] medias;
    [SerializeField] private NavigationMedia[] navigations;
    [SerializeField] private Variables variables;

    private int? distanceInMeters;
    private bool isFinish;
    private bool notification;

    public Character Character => character;
    public TextAsset ChatAsset => chatAsset;
    public string Theme => theme;
    public string By => by;
    public string URL => url;

    public ABagMedia[] Medias => medias;
    public NavigationMedia[] Navigations => navigations;
    public Variables Variables => variables;

    public string ChatSave { get; private set; }
    public string VarSave { get; private set; }

    public string ChatSaveLocation => $"{Application.persistentDataPath}/{name}/Chat.tavu";
    public string VarSaveLocation => $"{Application.persistentDataPath}/{name}/Variables.tavu";

    public bool Notification
    {
        get => notification;
        set
        {
            notification = value;
            PlayerPrefs.SetInt($"{name}_Notification", notification ? 1 : 0);
        }
    }

    public float Progress
    {
        get
        {
            if (MediasCount * MediasUnlockedCount > 0)
                return 1f / MediasCount * MediasUnlockedCount;
            return 0;
        }
    }

    public int? DistanceInMeters
    {
        get => distanceInMeters;
        private set
        {
            if (value != null)
            {
                distanceInMeters = value;
                PlayerPrefs.SetInt($"{name}_DistanceInMeters", distanceInMeters.Value);
            }
        }
    }

    public bool IsFinish
    {
        get => isFinish;
        set
        {
            isFinish = value;
            PlayerPrefs.SetInt($"{name}_IsFinish", isFinish ? 1 : 0);
        }
    }

    public bool CanProgress => chatAsset != null;
    public bool LocationIsValid => !location.IsNull();
    public bool HasURL => !string.IsNullOrEmpty(URL);
    public int MediasUnlockedCount => medias.Count(x => x.Unlocked);
    public int MediasCount => medias.Length;
    public bool HasChatSave => !string.IsNullOrEmpty(ChatSave);
    public bool HasVarSave => !string.IsNullOrEmpty(VarSave);

    [ContextMenu("Load")]
    public void Load()
    {
        notification = PlayerPrefs.GetInt($"{name}_Notification", 0) != 0;
        isFinish = PlayerPrefs.GetInt($"{name}_IsFinish", 0) != 0;
        if (PlayerPrefs.HasKey($"{name}_DistanceInMeters"))
            distanceInMeters = PlayerPrefs.GetInt($"{name}_DistanceInMeters", 0);

        CreateSaveDirectoryIfNotExists();
        ChatSave = File.Exists(ChatSaveLocation) ? File.ReadAllText(ChatSaveLocation) : null;
        VarSave = File.Exists(VarSaveLocation) ? File.ReadAllText(VarSaveLocation) : null;

        if (HasVarSave)
            LoadVariables();
        else
            variables.InitVariables();
    }

    
    public void SaveChat(ChatSaved chatSaved)
    {
        ChatSave = JsonUtility.ToJson(chatSaved);
        File.WriteAllText(ChatSaveLocation, ChatSave);
    }
    
    public ChatSaved LoadChatSaved()
    {
        return JsonUtility.FromJson<ChatSaved>(ChatSave);
    }
    
    
    public void SaveVariables()
    {
        if (Variables.content == null || Variables.content.Length == 0)
            return;

        VarSave = JsonUtility.ToJson(Variables);
        File.WriteAllText(VarSaveLocation, VarSave);
    }

    private void LoadVariables()
    {
        var variablesSaved = JsonUtility.FromJson<Variables>(VarSave);
        foreach (var variable in variablesSaved.content)
            variables.FindOrCreateVariable(variable.name).value = variable.value;
    }
    

    [ContextMenu("Unlock")]
    public void Unlock()
    {
        foreach (var media in Medias)
            media.Unlock();
    }

    public void ComputeDistanceBetweenUserLocationAndRouteLocation(Location userLocation)
    {
        DistanceInMeters = (int)Mathf.Round(Location.ComputeDistanceInMetersBetweenLocations(userLocation, location));
    }
    
    
    private void CreateSaveDirectoryIfNotExists()
    {
        var folderPath = Path.Combine(Application.persistentDataPath, name);
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);
    }
}
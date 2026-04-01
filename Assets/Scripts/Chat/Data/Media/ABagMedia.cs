//-----------------------------------------------------------------------
// <copyright file="ABagMedia.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

public abstract class ABagMedia : AMedia, IPlayerPrefs
{
    private bool unlocked;

    public bool Unlocked
    {
        get => unlocked;
        set
        {
            unlocked = value;
            PlayerPrefs.SetInt("Media_" + name, unlocked ? 1 : 0);
        }
    }

    [ContextMenu("Load")]
    public void Load()
    {
        unlocked = PlayerPrefs.GetInt("Media_" + name, 0) != 0;
    }

    [ContextMenu("Unlock")]
    public void Unlock()
    {
        Unlocked = true;
    }
}
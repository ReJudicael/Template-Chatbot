//-----------------------------------------------------------------------
// <copyright file="GroupSettingsItem.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

public class GroupSettingsItem : MonoBehaviour
{
    public void Select(ToggleButton button)
    {
        foreach (var toggleButton in GetComponentsInChildren<ToggleButton>())
            toggleButton.HasBeenClicked(toggleButton == button);
    }
}
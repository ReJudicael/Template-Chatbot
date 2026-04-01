//-----------------------------------------------------------------------
// <copyright file="SettingsCategoryGroup.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

public class SettingsCategoryGroup : MonoBehaviour
{
    [SerializeField] private GroupSettingsItem groupSettingsItem;

    public GroupSettingsItem GroupSettingsItem => groupSettingsItem;
}
//-----------------------------------------------------------------------
// <copyright file="ToggleButton.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ToggleButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public bool ButtonOn;
    public bool DontSelect;

    public Graphic graphic;

    public Color SelectedColor;
    public Color HoveredColor;

    public Color NormalColor;

    public UnityEvent Event;

    public GroupSettingsItem GroupSettingsItem;
    private Button button;

    public void OnPointerClick(PointerEventData eventData)
    {
        Select();
        Event?.Invoke();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (ButtonOn) return;
        graphic.color = HoveredColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (ButtonOn) return;
        graphic.color = NormalColor;
    }

    public void HasBeenClicked(bool clicked)
    {
        ButtonOn = clicked;
        if (clicked && !DontSelect)
            graphic.color = SelectedColor;
        else
            graphic.color = NormalColor;
    }

    public void Select()
    {
        if (!DontSelect)
            GroupSettingsItem.Select(this);
    }
}
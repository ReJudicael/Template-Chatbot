//-----------------------------------------------------------------------
// <copyright file="BagButtonsCollapseOrExpand.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using System.Linq;
using UnityEngine;

public class BagButtonsCollapseOrExpand : MonoBehaviour
{
    [SerializeField] private GameObject expandAllButtonGO;

    [SerializeField] private GameObject collapseAllButtonGO;

    [SerializeField] private Transform transformParentOpenClose;

    public void UpdateButtons()
    {
        var bagOpenCount = transformParentOpenClose.GetComponentsInChildren<OpenCloseEvent>().Count(x => x.IsOpen);
        expandAllButtonGO.SetActive(bagOpenCount == 0);
        collapseAllButtonGO.SetActive(bagOpenCount > 0);
    }

    public void CollapseAll()
    {
        foreach (var a in transformParentOpenClose.GetComponentsInChildren<OpenCloseEvent>())
            a.OnClose();
    }

    public void ExpandAll()
    {
        foreach (var a in transformParentOpenClose.GetComponentsInChildren<OpenCloseEvent>())
            a.OnOpen();
    }
}
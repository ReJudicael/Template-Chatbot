//-----------------------------------------------------------------------
// <copyright file="SetMediaContentToBagCellItem.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(BagCellItem))]
public class SetMediaContentToBagCellItem : MonoBehaviour
{
    [SerializeField] private BagCellItem bagCellItem;

    public ABagMedia Media { get; private set; }

    public BagCellItem BagCellItem => bagCellItem;

    public void Set(ABagMedia m)
    {
        Media = m;

#if UNITY_EDITOR
        name = Media.Title;
#endif // UNITY_EDITOR

        Actualize();
    }

    public void Actualize()
    {
        bagCellItem.Unlocked = Media.Unlocked;
        if (!BagCellItem.Unlocked)
            return;

        bagCellItem.Preview = Media.Preview;
        bagCellItem.GifData = Media.GifData;
        bagCellItem.Is3D = Media is ARMedia;
        bagCellItem.AspectMode = Media.AspectMode;

        var onClickEvent = new Button.ButtonClickedEvent();
        switch (Media)
        {
            case ImageMedia i:
                onClickEvent.AddListener(() => GameManager.Instance.OpenImageViewer(i));
                break;
            case ARMedia a:
                onClickEvent.AddListener(() => GameManager.Instance.OpenObjectScene(a));
                break;
        }

        bagCellItem.OnClickEvent = onClickEvent;
    }
}